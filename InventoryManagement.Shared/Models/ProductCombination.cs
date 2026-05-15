using System;
using System.Collections.Generic;

namespace InventoryManagement.Shared.Models
{
    public class ProductCombination
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal CurrentStock { get; set; }

        // Navigation
        public Product? Product { get; set; }
        public ICollection<ProductVariantOption> Options { get; set; } = new List<ProductVariantOption>();
    }
}
