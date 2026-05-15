using System;

namespace InventoryManagement.Shared.Models
{
    public class PurchaseDetail
    {
        public Guid Id { get; set; }
        public Guid PurchaseId { get; set; }
        public Guid ProductCombinationId { get; set; }
        
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Total { get; set; }

        // Navigation
        public Purchase? Purchase { get; set; }
        public ProductCombination? ProductCombination { get; set; }
    }
}
