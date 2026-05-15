using System;
using System.Collections.Generic;

namespace InventoryManagement.Shared.Models
{
    public class Product
    {
        public Guid Id { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset UpdatedDate { get; set; }
        public Guid CreatedUser { get; set; }
        public bool IsFavourite { get; set; }
        public bool Active { get; set; }
        public string HSNCode { get; set; } = string.Empty;
        public decimal TotalStock { get; set; }

        // Navigation
        public User? Creator { get; set; }
        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
        public ICollection<ProductCombination> Combinations { get; set; } = new List<ProductCombination>();
    }
}
