using System.ComponentModel.DataAnnotations;

namespace CustomerManagement.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }
        public bool IsPaid { get; set; }
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
        public string ShippingAddress { get; set; }
        public string ShippingCity { get; set; }
        public string ShippingPostalCode { get; set; }
        public string ShippingPhone { get; set; }
        public string Notes { get; set; }
    }

    public class OrderItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class CheckoutDto
    {
        [Required(ErrorMessage = "Shipping address is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 200 characters")]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
        [Display(Name = "City")]
        public string ShippingCity { get; set; }

        [Required(ErrorMessage = "Postal code is required")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Postal code must be between 3 and 20 characters")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Postal code must contain only numbers")]
        [Display(Name = "Postal Code")]
        public string ShippingPostalCode { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "Phone number must be between 10 and 20 characters")]
        [Display(Name = "Phone Number")]
        public string ShippingPhone { get; set; }

        [Required(ErrorMessage = "Please select a payment method")]
        [Range(1, 5, ErrorMessage = "Please select a valid payment method")]
        [Display(Name = "Payment Method")]
        public int PaymentMethod { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        [Display(Name = "Order Notes (Optional)")]
        public string Notes { get; set; }
    }

    // Payment method enum for display
    public enum PaymentMethodType
    {
        [Display(Name = "Credit Card")]
        CreditCard = 1,

        [Display(Name = "Debit Card")]
        DebitCard = 2,

        [Display(Name = "PayPal")]
        PayPal = 3,

        [Display(Name = "Bank Transfer")]
        BankTransfer = 4,

        [Display(Name = "Cash on Delivery")]
        CashOnDelivery = 5
    }
}