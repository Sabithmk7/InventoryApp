using System;
using System.Collections.Generic;

namespace InventoryManagement.Shared.Models.DTOs
{
    public class InvoiceDto
    {
        public Guid? Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime? InvoiceDate { get; set; } = DateTime.Now;
        public string CustomerName { get; set; } = string.Empty;
        
        public decimal GrossAmount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal AdditionalDiscountPercentage { get; set; }
        public decimal AdditionalDiscountAmount { get; set; }
        public string TaxMode { get; set; } = "Exc Tax"; // Exc Tax, Inc Tax, Round Off
        public decimal RoundOff { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal NetAmount { get; set; }
        
        public List<InvoiceItemDto> Items { get; set; } = new();
    }

    public class InvoiceItemDto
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

    public class InvoiceListDto
    {
        public Guid Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTimeOffset InvoiceDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal NetAmount { get; set; }
    }
}
