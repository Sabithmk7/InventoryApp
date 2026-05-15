using Microsoft.EntityFrameworkCore;
using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces;
using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;

namespace InventoryManagement.API.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<ProductListDto>> GetProductsAsync(int page, int pageSize, string? search)
        {
            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.ProductName.Contains(search) || p.ProductCode.Contains(search));
            }

            if (page < 1) page = 1;

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(p => p.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductListDto
                {
                    Id = p.Id,
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    HSNCode = p.HSNCode,
                    TotalStock = p.Combinations.Sum(c => c.CurrentStock),
                    IsFavourite = p.IsFavourite,
                    Active = p.Active,
                    CreatedDate = p.CreatedDate
                })
                .ToListAsync();

            return new PagedResult<ProductListDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ProductCreateUpdateDto?> GetProductByIdAsync(Guid id)
        {
            var product = await _context.Products
                .Include(p => p.Variants)
                    .ThenInclude(v => v.Options)
                .Include(p => p.Combinations)
                    .ThenInclude(c => c.Options)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return null;

            return new ProductCreateUpdateDto
            {
                Id = product.Id,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                HSNCode = product.HSNCode,
                IsFavourite = product.IsFavourite,
                Active = product.Active,
                TotalStock = product.Combinations.Sum(c => c.CurrentStock),
                Variants = product.Variants.Select(v => new VariantDto
                {
                    Id = v.Id,
                    Name = v.Name,
                    Options = v.Options.Select(o => new OptionDto
                    {
                        Id = o.Id,
                        Value = o.Value
                    }).ToList()
                }).ToList(),
                Combinations = product.Combinations.Select(c => new CombinationDto
                {
                    Id = c.Id,
                    SKU = c.SKU,
                    DisplayName = c.DisplayName,
                    Rate = c.Rate,
                    SellingPrice = c.SellingPrice,
                    OptionIds = c.Options.Select(o => o.Id).ToList()
                }).ToList()
            };
        }

        public async Task<Guid> SaveOrUpdateProductAsync(ProductCreateUpdateDto dto, Guid userId)
        {
            Product? product;
            if (dto.Id == null || dto.Id == Guid.Empty)
            {
                // Check for duplicate SKUs across the system
                var skus = dto.Combinations.Select(c => c.SKU).ToList();
                var existingSku = await _context.ProductCombinations.AnyAsync(pc => skus.Contains(pc.SKU));
                if (existingSku) throw new Exception("One or more SKUs already exist in the system.");

                product = new Product
                {
                    Id = Guid.NewGuid(),
                    CreatedDate = DateTimeOffset.Now,
                    CreatedUser = userId
                };
                _context.Products.Add(product);
            }
            else
            {
                product = await _context.Products
                    .Include(p => p.Variants).ThenInclude(v => v.Options)
                    .Include(p => p.Combinations).ThenInclude(c => c.Options)
                    .FirstOrDefaultAsync(p => p.Id == dto.Id);

                if (product == null) throw new Exception("Product not found");

                // Check for duplicate SKUs in OTHER products
                var skus = dto.Combinations.Select(c => c.SKU).ToList();
                var existingSku = await _context.ProductCombinations
                    .AnyAsync(pc => pc.ProductId != dto.Id && skus.Contains(pc.SKU));
                if (existingSku) throw new Exception("One or more SKUs already exist on another product.");

                
                var incomingCombinationIds = dto.Combinations.Where(c => c.Id != Guid.Empty).Select(c => c.Id).ToList();
                var combinationsToRemove = product.Combinations.Where(c => !incomingCombinationIds.Contains(c.Id)).ToList();
                _context.ProductCombinations.RemoveRange(combinationsToRemove);

                var incomingVariantIds = dto.Variants.Where(v => v.Id != Guid.Empty).Select(v => v.Id).ToList();
                var variantsToRemove = product.Variants.Where(v => !incomingVariantIds.Contains(v.Id)).ToList();
                _context.ProductVariants.RemoveRange(variantsToRemove);
            }

            product.ProductName = dto.ProductName ?? string.Empty;
            if (dto.Id == null || dto.Id == Guid.Empty)
            {
                product.ProductCode = dto.ProductCode ?? string.Empty;
            }
            product.HSNCode = dto.HSNCode ?? string.Empty;
            product.IsFavourite = dto.IsFavourite;
            product.Active = dto.Active;
            product.UpdatedDate = DateTimeOffset.Now;

            await ProcessVariantsAndCombinations(product, dto);
            await _context.SaveChangesAsync();
            return product.Id;
        }

        private async Task ProcessVariantsAndCombinations(Product product, ProductCreateUpdateDto dto)
        {
            var optionMapping = new Dictionary<Guid, ProductVariantOption>();

            foreach (var vDto in dto.Variants)
            {
                var variant = product.Variants.FirstOrDefault(v => v.Id == vDto.Id && v.Id != Guid.Empty);
                if (variant == null)
                {
                    variant = new ProductVariant { Id = Guid.NewGuid(), ProductId = product.Id };
                    product.Variants.Add(variant);
                }
                variant.Name = vDto.Name ?? string.Empty;

                foreach (var oDto in vDto.Options)
                {
                    var option = variant.Options.FirstOrDefault(o => o.Id == oDto.Id && o.Id != Guid.Empty);
                    if (option == null)
                    {
                        option = new ProductVariantOption { Id = Guid.NewGuid(), ProductVariantId = variant.Id };
                        variant.Options.Add(option);
                    }
                    option.Value = oDto.Value ?? string.Empty;

                    if (oDto.Id.HasValue)
                    {
                        optionMapping[oDto.Id.Value] = option;
                    }
                    else
                    {
                        optionMapping[Guid.NewGuid()] = option; // Fallback for new options
                    }
                }
            }

            foreach (var cDto in dto.Combinations)
            {
                var combination = product.Combinations.FirstOrDefault(c => c.Id == cDto.Id && c.Id != Guid.Empty);
                if (combination == null)
                {
                    combination = new ProductCombination { Id = Guid.NewGuid(), ProductId = product.Id };
                    product.Combinations.Add(combination);
                }

                combination.SKU = cDto.SKU ?? string.Empty;
                combination.DisplayName = cDto.DisplayName ?? string.Empty;
                combination.Rate = cDto.Rate;
                combination.SellingPrice = cDto.SellingPrice;
                combination.Barcode = cDto.SKU ?? string.Empty;

                combination.Options.Clear();
                foreach (var oId in cDto.OptionIds)
                {
                    if (optionMapping.TryGetValue(oId, out var option))
                    {
                        combination.Options.Add(option);
                    }
                }
            }
            await Task.CompletedTask;
        }

        public async Task<List<CombinationDto>> SearchProductCombinationsAsync(string? search, bool favouritesOnly = false)
        {
            var query = _context.ProductCombinations
                .Include(c => c.Product)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.SKU.Contains(search) || (c.Product != null && c.Product.ProductName.Contains(search)) || c.DisplayName.Contains(search));
            }

            if (favouritesOnly)
            {
                query = query.Where(c => c.Product != null && c.Product.IsFavourite);
            }

            return await query
                .OrderBy(c => c.DisplayName)
                .Take(20)
                .Select(c => new CombinationDto
                {
                    Id = c.Id,
                    SKU = c.SKU,
                    DisplayName = c.DisplayName == "Main" 
                        ? (c.Product != null ? c.Product.ProductName : "")
                        : $"{(c.Product != null ? c.Product.ProductName : "")} - {c.DisplayName}",
                    Rate = c.Rate,
                    SellingPrice = c.SellingPrice,
                    CurrentStock = c.CurrentStock
                })
                .ToListAsync();
        }

        public async Task ToggleFavouriteAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                product.IsFavourite = !product.IsFavourite;
                await _context.SaveChangesAsync();
            }
        }

        public async Task ToggleActiveAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                product.Active = !product.Active;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<PagedResult<StockTransactionDto>> GetStockTransactionsAsync(int page, int pageSize, string? search)
        {
            var query = _context.StockTransactions
                .Include(t => t.ProductCombination)
                    .ThenInclude(c => c!.Product)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(t => t.ProductCombination!.SKU.Contains(search) || 
                                         t.ProductCombination.DisplayName.Contains(search) ||
                                         t.ProductCombination.Product!.ProductName.Contains(search));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(t => t.TransactionDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new StockTransactionDto
                {
                    Id = t.Id,
                    ProductCombinationId = t.ProductCombinationId,
                    ProductName = t.ProductCombination!.Product!.ProductName,
                    SKU = t.ProductCombination.SKU,
                    Quantity = t.Quantity,
                    TransactionDate = t.TransactionDate,
                    TransactionType = t.Type.ToString(),
                    ReferenceId = t.ReferenceId
                })
                .ToListAsync();

            return new PagedResult<StockTransactionDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
