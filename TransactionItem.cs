using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuraStoreManagement.Models
{
    public class TransactionItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TransactionId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; }

        [Required]
        public int Quantity { get; set; }

        // Removed Column(TypeName) - EF6 handles decimal automatically
        public decimal UnitPrice { get; set; }

        // Removed Column(TypeName) - EF6 handles decimal automatically
        public decimal TotalPrice { get; set; }

        [ForeignKey("TransactionId")]
        public virtual Transaction Transaction { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }
}