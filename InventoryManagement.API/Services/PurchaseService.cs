using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces;
using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using InventoryManagement.Shared.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryManagement.API.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly ApplicationDbContext _context;

        public PurchaseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<PurchaseListDto>> GetPurchasesAsync(int page, int pageSize, string? search)
        {
            var query = _context.Purchases.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.PurchaseNumber.Contains(search) || p.SupplierName.Contains(search));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(p => p.PurchaseDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PurchaseListDto
                {
                    Id = p.Id,
                    PurchaseNumber = p.PurchaseNumber,
                    PurchaseDate = p.PurchaseDate,
                    SupplierName = p.SupplierName,
                    NetAmount = p.NetAmount
                })
                .ToListAsync();

            return new PagedResult<PurchaseListDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<PurchaseDto?> GetPurchaseByIdAsync(Guid id)
        {
            var purchase = await _context.Purchases
                .Include(p => p.Details)
                .ThenInclude(d => d.ProductCombination)
                .ThenInclude(pc => pc.Product)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (purchase == null) return null;

            return new PurchaseDto
            {
                Id = purchase.Id,
                PurchaseNumber = purchase.PurchaseNumber,
                PurchaseDate = purchase.PurchaseDate.DateTime,
                SupplierName = purchase.SupplierName,
                GrossAmount = purchase.GrossAmount,
                DiscountPercentage = purchase.DiscountPercentage,
                DiscountAmount = purchase.DiscountAmount,
                AdditionalDiscountPercentage = purchase.AdditionalDiscountPercentage,
                AdditionalDiscountAmount = purchase.AdditionalDiscountAmount,
                TaxMode = purchase.TaxMode,
                RoundOff = purchase.RoundOff,
                TaxAmount = purchase.TaxAmount,
                NetAmount = purchase.NetAmount,
                Items = purchase.Details.Select(d => new PurchaseItemDto
                {
                    Id = d.Id,
                    ProductCombinationId = d.ProductCombinationId,
                    ProductName = d.ProductCombination != null
                        ? (d.ProductCombination.DisplayName == "Main"
                            ? (d.ProductCombination.Product?.ProductName ?? "")
                            : $"{(d.ProductCombination.Product?.ProductName ?? "")} - {d.ProductCombination.DisplayName}")
                        : "",
                    SKU = d.ProductCombination?.SKU ?? "N/A",
                    Quantity = d.Quantity,
                    Rate = d.Rate,
                    DiscountPercentage = d.DiscountPercentage,
                    DiscountAmount = d.DiscountAmount,
                    TaxPercentage = d.TaxPercentage,
                    TaxAmount = d.TaxAmount,
                    Total = d.Total
                }).ToList()
            };
        }

        public async Task<Guid> SaveOrUpdatePurchaseAsync(PurchaseDto dto, Guid userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Purchase purchase;
                bool isNew = false;

                if (dto.Id.HasValue && dto.Id.Value != Guid.Empty)
                {
                    purchase = await _context.Purchases
                        .Include(p => p.Details)
                        .FirstOrDefaultAsync(p => p.Id == dto.Id.Value)
                        ?? throw new Exception("Purchase not found");

                    // Reverse old stock impacts: Purchases added stock, so we subtract it
                    foreach (var detail in purchase.Details)
                    {
                        var combination = await _context.ProductCombinations.FindAsync(detail.ProductCombinationId);
                        if (combination != null)
                        {
                            combination.CurrentStock -= detail.Quantity;
                        }
                    }

                    // Remove old transactions
                    var oldTransactions = await _context.StockTransactions
                        .Where(t => t.ReferenceId == purchase.Id && t.Type == TransactionType.Purchase)
                        .ToListAsync();
                    _context.StockTransactions.RemoveRange(oldTransactions);

                    // Clear old details
                    _context.PurchaseDetails.RemoveRange(purchase.Details);
                }
                else
                {
                    purchase = new Purchase { Id = Guid.NewGuid(), CreatedUser = userId };
                    _context.Purchases.Add(purchase);
                    isNew = true;
                }

                purchase.PurchaseNumber = dto.PurchaseNumber;
                purchase.PurchaseDate = dto.PurchaseDate ?? DateTime.Now;
                purchase.SupplierName = dto.SupplierName;
                purchase.GrossAmount = dto.GrossAmount;
                purchase.DiscountPercentage = dto.DiscountPercentage;
                purchase.DiscountAmount = dto.DiscountAmount;
                purchase.AdditionalDiscountPercentage = dto.AdditionalDiscountPercentage;
                purchase.AdditionalDiscountAmount = dto.AdditionalDiscountAmount;
                purchase.TaxMode = dto.TaxMode;
                purchase.RoundOff = dto.RoundOff;
                purchase.TaxAmount = dto.TaxAmount;
                purchase.NetAmount = dto.NetAmount;

                foreach (var itemDto in dto.Items)
                {
                    var detail = new PurchaseDetail
                    {
                        Id = Guid.NewGuid(),
                        PurchaseId = purchase.Id,
                        ProductCombinationId = itemDto.ProductCombinationId,
                        Quantity = itemDto.Quantity,
                        Rate = itemDto.Rate,
                        DiscountPercentage = itemDto.DiscountPercentage,
                        DiscountAmount = itemDto.DiscountAmount,
                        TaxPercentage = itemDto.TaxPercentage,
                        TaxAmount = itemDto.TaxAmount,
                        Total = itemDto.Total
                    };
                    _context.PurchaseDetails.Add(detail);

                    // Update stock: Purchases add stock
                    var combination = await _context.ProductCombinations.FindAsync(itemDto.ProductCombinationId);
                    if (combination != null)
                    {
                        combination.CurrentStock += itemDto.Quantity;
                    }

                    // Record transaction
                    var st = new StockTransaction
                    {
                        Id = Guid.NewGuid(),
                        ProductCombinationId = itemDto.ProductCombinationId,
                        Quantity = itemDto.Quantity, // Positive for purchase
                        TransactionDate = purchase.PurchaseDate,
                        Type = TransactionType.Purchase,
                        ReferenceId = purchase.Id
                    };
                    _context.StockTransactions.Add(st);
                }

                if (isNew)
                {
                    // Update document numbering
                    var setup = await _context.DocumentNumberingSetups
                        .FirstOrDefaultAsync(s => s.DocumentType == "Purchase");
                    if (setup != null)
                    {
                        setup.CurrentNumber++;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return purchase.Id;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DeletePurchaseAsync(Guid id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var purchase = await _context.Purchases
                    .Include(p => p.Details)
                    .FirstOrDefaultAsync(p => p.Id == id)
                    ?? throw new Exception("Purchase not found");

                // Reverse stock impact: Purchases added stock, so we subtract it
                foreach (var detail in purchase.Details)
                {
                    var combination = await _context.ProductCombinations.FindAsync(detail.ProductCombinationId);
                    if (combination != null) combination.CurrentStock -= detail.Quantity;
                }

                var oldTransactions = await _context.StockTransactions
                    .Where(t => t.ReferenceId == purchase.Id && t.Type == TransactionType.Purchase)
                    .ToListAsync();
                _context.StockTransactions.RemoveRange(oldTransactions);

                // Manually remove details because cascade delete is disabled in DbContext
                _context.PurchaseDetails.RemoveRange(purchase.Details);

                _context.Purchases.Remove(purchase);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
