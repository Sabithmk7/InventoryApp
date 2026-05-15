using System;
using System.Collections.Generic;

namespace InventoryManagement.Shared.Models
{
    public class ProductVariantOption
    {
        public Guid Id { get; set; }
        public Guid ProductVariantId { get; set; }
        public string Value { get; set; } = string.Empty;

        // Navigation
        public ProductVariant? Variant { get; set; }
        public ICollection<ProductCombination> Combinations { get; set; } = new List<ProductCombination>();
    }
}
