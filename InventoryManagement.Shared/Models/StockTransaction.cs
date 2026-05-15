using System;
using InventoryManagement.Shared.Models.Enums;

namespace InventoryManagement.Shared.Models
{
    public class StockTransaction
    {
        public Guid Id { get; set; }
        public Guid ProductCombinationId { get; set; }
        public decimal Quantity { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public TransactionType Type { get; set; }
        public Guid ReferenceId { get; set; }

        // Navigation
        public ProductCombination? ProductCombination { get; set; }
    }
}
