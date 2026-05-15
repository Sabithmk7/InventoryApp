using System;
using System.Collections.Generic;

namespace InventoryManagement.Shared.Models
{
    public class Invoice
    {
        public Guid Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTimeOffset InvoiceDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;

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
        public ICollection<InvoiceDetail> Details { get; set; } = new List<InvoiceDetail>();
    }
}
