using System;
using System.Collections.Generic;

namespace InventoryManagement.Shared.Models.DTOs
{
    public class PurchaseDto
    {
        public Guid? Id { get; set; }
        public string PurchaseNumber { get; set; } = string.Empty;
        public DateTime? PurchaseDate { get; set; } = DateTime.Now;
        public string SupplierName { get; set; } = string.Empty;
        
        public decimal GrossAmount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal AdditionalDiscountPercentage { get; set; }
        public decimal AdditionalDiscountAmount { get; set; }
        public string TaxMode { get; set; } = "Exc Tax"; // Exc Tax, Inc Tax, Round Off
        public decimal RoundOff { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal NetAmount { get; set; }
        
        public List<PurchaseItemDto> Items { get; set; } = new();
    }

    public class PurchaseItemDto
    {
        public Guid? Id { get; set; }
        public Guid ProductCombinationId { get; set; }
        public string ProductName { get; set; } = string.Empty; // For UI display
        public string SKU { get; set; } = string.Empty; // For UI display
        
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Total { get; set; }
    }

    public class PurchaseListDto
    {
        public Guid Id { get; set; }
        public string PurchaseNumber { get; set; } = string.Empty;
        public DateTimeOffset PurchaseDate { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public decimal NetAmount { get; set; }
    }
}
