using System;

namespace InventoryManagement.Shared.Models.DTOs
{
    public class StockTransactionDto
    {
        public Guid Id { get; set; }
        public Guid ProductCombinationId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public Guid ReferenceId { get; set; }
    }
}
