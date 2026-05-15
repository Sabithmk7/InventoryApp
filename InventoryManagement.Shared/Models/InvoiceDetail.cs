using System;

namespace InventoryManagement.Shared.Models
{
    public class InvoiceDetail
    {
        public Guid Id { get; set; }
        public Guid InvoiceId { get; set; }
        public Guid ProductCombinationId { get; set; }
        
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Total { get; set; }

        // Navigation
        public Invoice? Invoice { get; set; }
        public ProductCombination? ProductCombination { get; set; }
    }
}
