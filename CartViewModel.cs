namespace POSCartApp.Models
{
    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new();

        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; } = 0;

        public int TotalItems => Items.Sum(x => x.Quantity);
        public decimal Subtotal => Items.Sum(x => x.Subtotal);
        public decimal TotalPayable => Math.Max(0, Subtotal + TaxAmount - DiscountAmount);
    }

}
