using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuraStoreManagement.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(50)]
        public string SKU { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        public int LowStockThreshold { get; set; } = 5;

        [MaxLength(50)]
        public string Barcode { get; set; }

        [MaxLength(500)]
        public string ImageUrl { get; set; }

        [NotMapped]
        public string Status => Quantity <= 0 ? "Out of Stock" : "Available";

        [NotMapped]
        public bool IsLowStock => Quantity > 0 && Quantity <= LowStockThreshold;

        [NotMapped]
        public string StockStatusColor => IsLowStock ? "Orange" : (Quantity <= 0 ? "Red" : "Green");
    }
}