IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Username] = 'admin')
BEGIN
    INSERT INTO [Users] ([Id], [Username], [Password], [Role]) 
    VALUES (NEWID(), 'admin', 'admin123', 'Admin');
END
GO


IF NOT EXISTS (SELECT 1 FROM [DocumentNumberingSetups] WHERE [DocumentType] = 'Purchase')
BEGIN
    INSERT INTO [DocumentNumberingSetups] ([Id], [DocumentType], [Prefix], [Suffix], [Separator], [CurrentNumber], [Padding])
    VALUES (NEWID(), 'Purchase', 'PUR', '', '-', 1, 4);
END
GO

IF NOT EXISTS (SELECT 1 FROM [DocumentNumberingSetups] WHERE [DocumentType] = 'Invoice')
BEGIN
    INSERT INTO [DocumentNumberingSetups] ([Id], [DocumentType], [Prefix], [Suffix], [Separator], [CurrentNumber], [Padding])
    VALUES (NEWID(), 'Invoice', 'INV', '', '/', 1, 4);
END
GO
