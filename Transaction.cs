using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuraStoreManagement.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string TransactionNumber { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string CashierName { get; set; }

        [Required]
        [MaxLength(10)]
        public string PaymentMethod { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Tax { get; set; }

        public decimal Total { get; set; }

        // Navigation property for EF6 (Virtual + ICollection)
        public virtual ICollection<TransactionItem> TransactionItems { get; set; } = new List<TransactionItem>();

        // Computed property (NotMapped for EF - won't be saved to database)
        [NotMapped]
        public string FormattedDate => TransactionDate.ToString("MMM dd, yyyy HH:mm");

        // For backward compatibility with existing code
        [NotMapped]
        public List<TransactionItem> Items
        {
            get => new List<TransactionItem>(TransactionItems);
            set
            {
                TransactionItems.Clear();
                foreach (var item in value)
                {
                    TransactionItems.Add(item);
                }
            }
        }
    }
}