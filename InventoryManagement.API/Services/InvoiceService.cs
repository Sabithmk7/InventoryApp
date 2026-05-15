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
    public class InvoiceService : IInvoiceService
    {
        private readonly ApplicationDbContext _context;

        public InvoiceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<InvoiceListDto>> GetInvoicesAsync(int page, int pageSize, string? search)
        {
            var query = _context.Invoices.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(i => i.InvoiceNumber.Contains(search) || i.CustomerName.Contains(search));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(i => i.InvoiceDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new InvoiceListDto
                {
                    Id = i.Id,
                    InvoiceNumber = i.InvoiceNumber,
                    InvoiceDate = i.InvoiceDate,
                    CustomerName = i.CustomerName,
                    NetAmount = i.NetAmount
                })
                .ToListAsync();

            return new PagedResult<InvoiceListDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<InvoiceDto?> GetInvoiceByIdAsync(Guid id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Details)
                .ThenInclude(d => d.ProductCombination)
                .ThenInclude(pc => pc.Product)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null) return null;

            return new InvoiceDto
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                InvoiceDate = invoice.InvoiceDate.DateTime,
                CustomerName = invoice.CustomerName,
                GrossAmount = invoice.GrossAmount,
                DiscountPercentage = invoice.DiscountPercentage,
                DiscountAmount = invoice.DiscountAmount,
                AdditionalDiscountPercentage = invoice.AdditionalDiscountPercentage,
                AdditionalDiscountAmount = invoice.AdditionalDiscountAmount,
                TaxMode = invoice.TaxMode,
                RoundOff = invoice.RoundOff,
                TaxAmount = invoice.TaxAmount,
                NetAmount = invoice.NetAmount,
                Items = invoice.Details.Select(d => new InvoiceItemDto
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

        public async Task<Guid> SaveOrUpdateInvoiceAsync(InvoiceDto dto, Guid userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Invoice invoice;
                bool isNew = false;

                if (dto.Id.HasValue && dto.Id.Value != Guid.Empty)
                {
                    invoice = await _context.Invoices
                        .Include(i => i.Details)
                        .FirstOrDefaultAsync(i => i.Id == dto.Id.Value)
                        ?? throw new Exception("Invoice not found");

                    // Reverse old stock impacts before applying new ones
                    foreach (var detail in invoice.Details)
                    {
                        var combination = await _context.ProductCombinations.FindAsync(detail.ProductCombinationId);
                        if (combination != null)
                        {
                            combination.CurrentStock += detail.Quantity; // Re-add sold stock
                        }
                    }

                    // Remove old transactions
                    var oldTransactions = await _context.StockTransactions
                        .Where(t => t.ReferenceId == invoice.Id && t.Type == TransactionType.Sale)
                        .ToListAsync();
                    _context.StockTransactions.RemoveRange(oldTransactions);

                    // Clear old details
                    _context.InvoiceDetails.RemoveRange(invoice.Details);
                }
                else
                {
                    invoice = new Invoice { Id = Guid.NewGuid(), CreatedUser = userId };
                    _context.Invoices.Add(invoice);
                    isNew = true;
                }

                invoice.InvoiceNumber = dto.InvoiceNumber;
                invoice.InvoiceDate = dto.InvoiceDate ?? DateTime.Now;
                invoice.CustomerName = dto.CustomerName;
                invoice.GrossAmount = dto.GrossAmount;
                invoice.DiscountPercentage = dto.DiscountPercentage;
                invoice.DiscountAmount = dto.DiscountAmount;
                invoice.AdditionalDiscountPercentage = dto.AdditionalDiscountPercentage;
                invoice.AdditionalDiscountAmount = dto.AdditionalDiscountAmount;
                invoice.TaxMode = dto.TaxMode;
                invoice.RoundOff = dto.RoundOff;
                invoice.TaxAmount = dto.TaxAmount;
                invoice.NetAmount = dto.NetAmount;

                foreach (var itemDto in dto.Items)
                {
                    var detail = new InvoiceDetail
                    {
                        Id = Guid.NewGuid(),
                        InvoiceId = invoice.Id,
                        ProductCombinationId = itemDto.ProductCombinationId,
                        Quantity = itemDto.Quantity,
                        Rate = itemDto.Rate,
                        DiscountPercentage = itemDto.DiscountPercentage,
                        DiscountAmount = itemDto.DiscountAmount,
                        TaxPercentage = itemDto.TaxPercentage,
                        TaxAmount = itemDto.TaxAmount,
                        Total = itemDto.Total
                    };
                    _context.InvoiceDetails.Add(detail);

                    // Update stock: Sales deduct stock
                    var combination = await _context.ProductCombinations.FindAsync(itemDto.ProductCombinationId);
                    if (combination != null)
                    {
                        combination.CurrentStock -= itemDto.Quantity;
                    }

                    // Record transaction
                    var st = new StockTransaction
                    {
                        Id = Guid.NewGuid(),
                        ProductCombinationId = itemDto.ProductCombinationId,
                        Quantity = -itemDto.Quantity, // Negative for sale
                        TransactionDate = invoice.InvoiceDate,
                        Type = TransactionType.Sale,
                        ReferenceId = invoice.Id
                    };
                    _context.StockTransactions.Add(st);
                }

                if (isNew)
                {
                    // Update document numbering
                    var setup = await _context.DocumentNumberingSetups
                        .FirstOrDefaultAsync(s => s.DocumentType == "Invoice");
                    if (setup != null)
                    {
                        setup.CurrentNumber++;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return invoice.Id;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteInvoiceAsync(Guid id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var invoice = await _context.Invoices
                    .Include(i => i.Details)
                    .FirstOrDefaultAsync(i => i.Id == id)
                    ?? throw new Exception("Invoice not found");

                // Reverse stock impact
                foreach (var detail in invoice.Details)
                {
                    var combination = await _context.ProductCombinations.FindAsync(detail.ProductCombinationId);
                    if (combination != null) combination.CurrentStock += detail.Quantity;
                }

                var oldTransactions = await _context.StockTransactions
                    .Where(t => t.ReferenceId == invoice.Id && t.Type == TransactionType.Sale)
                    .ToListAsync();
                _context.StockTransactions.RemoveRange(oldTransactions);

                // Manually remove details because cascade delete is disabled in DbContext
                _context.InvoiceDetails.RemoveRange(invoice.Details);

                _context.Invoices.Remove(invoice);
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
