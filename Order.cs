namespace POSCartApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public DateTime CreatedAt { get; set; }

        // Payment info
        public string? PaymentMode { get; set; }

        public int TotalItems { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalPayable { get; set; }

        public ICollection<OrderItem> Items { get; set; }
    }

}
