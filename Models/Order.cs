namespace WebApplication12.Models
{
    public class OrderItem
    {
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public User User { get; set; } = new();
        public List<OrderItem> Items { get; set; } = new();
    }
}