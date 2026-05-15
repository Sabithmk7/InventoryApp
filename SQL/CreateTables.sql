CREATE DATABASE InventoryManagementDb;
GO
USE InventoryManagementDb;
GO
IF OBJECT_ID(N'DocumentNumberingSetups', N'U') IS NULL
BEGIN
CREATE TABLE [DocumentNumberingSetups] (
    [Id] uniqueidentifier NOT NULL,
    [DocumentType] nvarchar(max) NOT NULL,
    [Prefix] nvarchar(max) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [Separator] nvarchar(max) NOT NULL,
    [CurrentNumber] bigint NOT NULL,
    [Padding] int NOT NULL DEFAULT 5,
    CONSTRAINT [PK_DocumentNumberingSetups] PRIMARY KEY ([Id])
);
END
GO


IF OBJECT_ID(N'Invoices', N'U') IS NULL
BEGIN
CREATE TABLE [Invoices] (
    [Id] uniqueidentifier NOT NULL,
    [InvoiceNumber] nvarchar(max) NOT NULL,
    [InvoiceDate] datetimeoffset NOT NULL,
    [CustomerName] nvarchar(max) NOT NULL,
    [GrossAmount] decimal(18,2) NOT NULL,
    [DiscountPercentage] decimal(18,2) NOT NULL,
    [DiscountAmount] decimal(18,2) NOT NULL,
    [AdditionalDiscountPercentage] decimal(18,2) NOT NULL DEFAULT 0,
    [AdditionalDiscountAmount] decimal(18,2) NOT NULL DEFAULT 0,
    [TaxMode] nvarchar(max) NOT NULL DEFAULT 'Exc Tax',
    [RoundOff] decimal(18,2) NOT NULL DEFAULT 0,
    [TaxAmount] decimal(18,2) NOT NULL,
    [NetAmount] decimal(18,2) NOT NULL,
    [CreatedUser] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Invoices] PRIMARY KEY ([Id])
);
END
GO


IF OBJECT_ID(N'Purchases', N'U') IS NULL
BEGIN
CREATE TABLE [Purchases] (
    [Id] uniqueidentifier NOT NULL,
    [PurchaseNumber] nvarchar(max) NOT NULL,
    [PurchaseDate] datetimeoffset NOT NULL,
    [SupplierName] nvarchar(max) NOT NULL,
    [GrossAmount] decimal(18,2) NOT NULL,
    [DiscountPercentage] decimal(18,2) NOT NULL,
    [DiscountAmount] decimal(18,2) NOT NULL,
    [AdditionalDiscountPercentage] decimal(18,2) NOT NULL DEFAULT 0,
    [AdditionalDiscountAmount] decimal(18,2) NOT NULL DEFAULT 0,
    [TaxMode] nvarchar(max) NOT NULL DEFAULT 'Exc Tax',
    [RoundOff] decimal(18,2) NOT NULL DEFAULT 0,
    [TaxAmount] decimal(18,2) NOT NULL,
    [NetAmount] decimal(18,2) NOT NULL,
    [CreatedUser] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Purchases] PRIMARY KEY ([Id])
);
END
GO


IF OBJECT_ID(N'Users', N'U') IS NULL
BEGIN
CREATE TABLE [Users] (
    [Id] uniqueidentifier NOT NULL,
    [Username] nvarchar(max) NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    [Role] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
END
GO


IF OBJECT_ID(N'Products', N'U') IS NULL
BEGIN
CREATE TABLE [Products] (
    [Id] uniqueidentifier NOT NULL,
    [ProductCode] nvarchar(max) NOT NULL,
    [ProductName] nvarchar(max) NOT NULL,
    [CreatedDate] datetimeoffset NOT NULL,
    [UpdatedDate] datetimeoffset NOT NULL,
    [CreatedUser] uniqueidentifier NOT NULL,
    [IsFavourite] bit NOT NULL,
    [Active] bit NOT NULL,
    [HSNCode] nvarchar(max) NOT NULL,
    [TotalStock] decimal(18,2) NOT NULL,
    [CreatorId] uniqueidentifier NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Products_Users_CreatorId] FOREIGN KEY ([CreatorId]) REFERENCES [Users] ([Id])
);
END
GO


IF OBJECT_ID(N'ProductCombinations', N'U') IS NULL
BEGIN
CREATE TABLE [ProductCombinations] (
    [Id] uniqueidentifier NOT NULL,
    [ProductId] uniqueidentifier NOT NULL,
    [SKU] nvarchar(max) NOT NULL,
    [DisplayName] nvarchar(max) NOT NULL,
    [Barcode] nvarchar(max) NOT NULL,
    [Rate] decimal(18,2) NOT NULL,
    [SellingPrice] decimal(18,2) NOT NULL,
    [CurrentStock] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_ProductCombinations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductCombinations_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION
);
END
GO


IF OBJECT_ID(N'ProductVariants', N'U') IS NULL
BEGIN
CREATE TABLE [ProductVariants] (
    [Id] uniqueidentifier NOT NULL,
    [ProductId] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ProductVariants] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductVariants_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION
);
END
GO


IF OBJECT_ID(N'InvoiceDetails', N'U') IS NULL
BEGIN
CREATE TABLE [InvoiceDetails] (
    [Id] uniqueidentifier NOT NULL,
    [InvoiceId] uniqueidentifier NOT NULL,
    [ProductCombinationId] uniqueidentifier NOT NULL,
    [Quantity] decimal(18,2) NOT NULL,
    [Rate] decimal(18,2) NOT NULL,
    [DiscountPercentage] decimal(18,2) NOT NULL,
    [DiscountAmount] decimal(18,2) NOT NULL,
    [TaxPercentage] decimal(18,2) NOT NULL,
    [TaxAmount] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_InvoiceDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_InvoiceDetails_Invoices_InvoiceId] FOREIGN KEY ([InvoiceId]) REFERENCES [Invoices] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_InvoiceDetails_ProductCombinations_ProductCombinationId] FOREIGN KEY ([ProductCombinationId]) REFERENCES [ProductCombinations] ([Id]) ON DELETE NO ACTION
);
END
GO


IF OBJECT_ID(N'PurchaseDetails', N'U') IS NULL
BEGIN
CREATE TABLE [PurchaseDetails] (
    [Id] uniqueidentifier NOT NULL,
    [PurchaseId] uniqueidentifier NOT NULL,
    [ProductCombinationId] uniqueidentifier NOT NULL,
    [Quantity] decimal(18,2) NOT NULL,
    [Rate] decimal(18,2) NOT NULL,
    [DiscountPercentage] decimal(18,2) NOT NULL,
    [DiscountAmount] decimal(18,2) NOT NULL,
    [TaxPercentage] decimal(18,2) NOT NULL,
    [TaxAmount] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_PurchaseDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PurchaseDetails_ProductCombinations_ProductCombinationId] FOREIGN KEY ([ProductCombinationId]) REFERENCES [ProductCombinations] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseDetails_Purchases_PurchaseId] FOREIGN KEY ([PurchaseId]) REFERENCES [Purchases] ([Id]) ON DELETE NO ACTION
);
END
GO


IF OBJECT_ID(N'StockTransactions', N'U') IS NULL
BEGIN
CREATE TABLE [StockTransactions] (
    [Id] uniqueidentifier NOT NULL,
    [ProductCombinationId] uniqueidentifier NOT NULL,
    [Quantity] decimal(18,2) NOT NULL,
    [TransactionDate] datetimeoffset NOT NULL,
    [Type] int NOT NULL,
    [ReferenceId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_StockTransactions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StockTransactions_ProductCombinations_ProductCombinationId] FOREIGN KEY ([ProductCombinationId]) REFERENCES [ProductCombinations] ([Id]) ON DELETE NO ACTION
);
END
GO


IF OBJECT_ID(N'ProductVariantOptions', N'U') IS NULL
BEGIN
CREATE TABLE [ProductVariantOptions] (
    [Id] uniqueidentifier NOT NULL,
    [ProductVariantId] uniqueidentifier NOT NULL,
    [Value] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ProductVariantOptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductVariantOptions_ProductVariants_ProductVariantId] FOREIGN KEY ([ProductVariantId]) REFERENCES [ProductVariants] ([Id]) ON DELETE NO ACTION
);
END
GO


IF OBJECT_ID(N'ProductCombinationProductVariantOption', N'U') IS NULL
BEGIN
CREATE TABLE [ProductCombinationProductVariantOption] (
    [CombinationsId] uniqueidentifier NOT NULL,
    [OptionsId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_ProductCombinationProductVariantOption] PRIMARY KEY ([CombinationsId], [OptionsId]),
    CONSTRAINT [FK_ProductCombinationProductVariantOption_ProductCombinations_CombinationsId] FOREIGN KEY ([CombinationsId]) REFERENCES [ProductCombinations] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductCombinationProductVariantOption_ProductVariantOptions_OptionsId] FOREIGN KEY ([OptionsId]) REFERENCES [ProductVariantOptions] ([Id]) ON DELETE NO ACTION
);
END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_InvoiceDetails_InvoiceId' AND object_id = OBJECT_ID('InvoiceDetails'))
BEGIN
CREATE INDEX [IX_InvoiceDetails_InvoiceId] ON [InvoiceDetails] ([InvoiceId]);
END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_InvoiceDetails_ProductCombinationId' AND object_id = OBJECT_ID('InvoiceDetails'))
BEGIN
CREATE INDEX [IX_InvoiceDetails_ProductCombinationId] ON [InvoiceDetails] ([ProductCombinationId]);
END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_ProductCombinationProductVariantOption_OptionsId' AND object_id = OBJECT_ID('ProductCombinationProductVariantOption'))
BEGIN
CREATE INDEX [IX_ProductCombinationProductVariantOption_OptionsId] ON [ProductCombinationProductVariantOption] ([OptionsId]);
END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_ProductCombinations_ProductId' AND object_id = OBJECT_ID('ProductCombinations'))
BEGIN
CREATE INDEX [IX_ProductCombinations_ProductId] ON [ProductCombinations] ([ProductId]);
END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_Products_CreatorId' AND object_id = OBJECT_ID('Products'))
BEGIN
CREATE INDEX [IX_Products_CreatorId] ON [Products] ([CreatorId]);
END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_ProductVariantOptions_ProductVariantId' AND object_id = OBJECT_ID('ProductVariantOptions'))
BEGIN
CREATE INDEX [IX_ProductVariantOptions_ProductVariantId] ON [ProductVariantOptions] ([ProductVariantId]);
END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_ProductVariants_ProductId' AND object_id = OBJECT_ID('ProductVariants'))
BEGIN
CREATE INDEX [IX_ProductVariants_ProductId] ON [ProductVariants] ([ProductId]);
END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_PurchaseDetails_ProductCombinationId' AND object_id = OBJECT_ID('PurchaseDetails'))
BEGIN
CREATE INDEX [IX_PurchaseDetails_ProductCombinationId] ON [PurchaseDetails] ([ProductCombinationId]);
END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_PurchaseDetails_PurchaseId' AND object_id = OBJECT_ID('PurchaseDetails'))
BEGIN
CREATE INDEX [IX_PurchaseDetails_PurchaseId] ON [PurchaseDetails] ([PurchaseId]);
END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_StockTransactions_ProductCombinationId' AND object_id = OBJECT_ID('StockTransactions'))
BEGIN
CREATE INDEX [IX_StockTransactions_ProductCombinationId] ON [StockTransactions] ([ProductCombinationId]);
END
GO



