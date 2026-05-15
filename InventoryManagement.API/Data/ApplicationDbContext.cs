using Microsoft.EntityFrameworkCore;
using InventoryManagement.Shared.Models;

namespace InventoryManagement.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductVariantOption> ProductVariantOptions { get; set; }
        public DbSet<ProductCombination> ProductCombinations { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
        public DbSet<DocumentNumberingSetup> DocumentNumberingSetups { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceDetail> InvoiceDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Disable all cascade deletes to prevent SQL Server multiple cascade path issues
            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var fk in cascadeFKs)
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Entity<ProductCombination>()
                .HasIndex(pc => pc.SKU)
                .IsUnique();

            modelBuilder.Entity<DocumentNumberingSetup>().HasData(
                new DocumentNumberingSetup { Id = Guid.NewGuid(), DocumentType = "Purchase", Prefix = "PUR", Separator = "-", Suffix = "", CurrentNumber = 1 },
                new DocumentNumberingSetup { Id = Guid.NewGuid(), DocumentType = "Invoice", Prefix = "INV", Separator = "/", Suffix = "", CurrentNumber = 1 }
            );
        }
    }
}
