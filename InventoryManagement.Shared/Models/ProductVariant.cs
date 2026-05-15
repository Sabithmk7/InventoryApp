using System;
using System.Collections.Generic;

namespace InventoryManagement.Shared.Models
{
    public class ProductVariant
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation
        public Product? Product { get; set; }
        public ICollection<ProductVariantOption> Options { get; set; } = new List<ProductVariantOption>();
    }
}
