using CustomerManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommercePlatform.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }
        public virtual User User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public virtual ICollection<CartItem> CartItems { get; set; }

        [NotMapped]
        public decimal TotalAmount => CartItems?.Sum(item => item.TotalPrice) ?? 0;

        [NotMapped]
        public int TotalItems => CartItems?.Sum(item => item.Quantity) ?? 0;
    }
}