using System.Data.Entity;
using MySql.Data.EntityFramework;
using AuraStoreManagement.Models;

namespace AuraStoreManagement
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=DefaultConnection")
        {
            // Optional: Enable lazy loading
            this.Configuration.LazyLoadingEnabled = true;

            // Optional: Auto create database if not exists (for development)
            // Database.SetInitializer(new CreateDatabaseIfNotExists<AppDbContext>());
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<TransactionItem> TransactionItems { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User table
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasMaxLength(20)
                .IsRequired();

            // Configure Transaction table
            modelBuilder.Entity<Transaction>()
                .Property(t => t.PaymentMethod)
                .HasMaxLength(10)
                .IsRequired();

            // Configure TransactionItem relationships
            modelBuilder.Entity<TransactionItem>()
                .HasRequired(ti => ti.Transaction)
                .WithMany(t => t.TransactionItems)
                .HasForeignKey(ti => ti.TransactionId);

            modelBuilder.Entity<TransactionItem>()
                .HasRequired(ti => ti.Product)
                .WithMany()
                .HasForeignKey(ti => ti.ProductId);

            // Configure decimal precision
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Subtotal)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Tax)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Total)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TransactionItem>()
                .Property(ti => ti.UnitPrice)
                .HasPrecision(10, 2);

            modelBuilder.Entity<TransactionItem>()
                .Property(ti => ti.TotalPrice)
                .HasPrecision(10, 2);
        }
    }
}