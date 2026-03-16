using Order_Management.Data;

namespace Order_Management.Models
{
    public class OrderModel
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public Customer Customer { get; set; } = new Customer();
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
    public class OrderCreateModel
    {
        public int CustomerId { get; set; }
        public List<OrderItemCreateModel> Items { get; set; } = new List<OrderItemCreateModel>();
    }

    public class OrderItemCreateModel
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
