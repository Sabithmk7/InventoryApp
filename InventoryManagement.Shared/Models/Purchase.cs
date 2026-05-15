using System;
using System.Collections.Generic;

namespace InventoryManagement.Shared.Models
{
    public class Purchase
    {
        public Guid Id { get; set; }
        public string PurchaseNumber { get; set; } = string.Empty;
        public DateTimeOffset PurchaseDate { get; set; }
        public string SupplierName { get; set; } = string.Empty;

        public decimal GrossAmount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal AdditionalDiscountPercentage { get; set; }
        public decimal AdditionalDiscountAmount { get; set; }
        public string TaxMode { get; set; } = "Exc Tax";
        public decimal RoundOff { get; set; }
        public decimal NetAmount { get; set; }

        public Guid CreatedUser { get; set; }

        // Navigation
        public ICollection<PurchaseDetail> Details { get; set; } = new List<PurchaseDetail>();
    }
}
