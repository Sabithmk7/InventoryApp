using System;
using System.Collections.Generic;

namespace InventoryManagement.Shared.Models.DTOs
{
    public class ProductListDto
    {
        public Guid Id { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string HSNCode { get; set; } = string.Empty;
        public decimal TotalStock { get; set; }
        public bool IsFavourite { get; set; }
        public bool Active { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }

    public class ProductCreateUpdateDto
    {
        public Guid? Id { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string HSNCode { get; set; } = string.Empty;
        public decimal TotalStock { get; set; }
        public bool IsFavourite { get; set; }
        public bool Active { get; set; } = true;

        public List<VariantDto> Variants { get; set; } = new();
        public List<CombinationDto> Combinations { get; set; } = new();
    }

    public class VariantDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<OptionDto> Options { get; set; } = new();
    }

    public class OptionDto
    {
        public Guid? Id { get; set; }
        public string Value { get; set; } = string.Empty;
    }

    public class CombinationDto
    {
        public Guid? Id { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal CurrentStock { get; set; }
        public List<Guid> OptionIds { get; set; } = new();
    }

}
