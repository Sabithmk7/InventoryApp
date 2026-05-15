using System;

namespace InventoryManagement.Shared.Models
{
    public class DocumentNumberingSetup
    {
        public Guid Id { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string Prefix { get; set; } = string.Empty;
        public string Suffix { get; set; } = string.Empty;
        public string Separator { get; set; } = string.Empty;
        public long CurrentNumber { get; set; }
        public int Padding { get; set; } = 5;
    }
}
