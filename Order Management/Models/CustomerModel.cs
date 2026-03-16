using Order_Management.Data;

namespace Order_Management.Models
{
    public class CustomerModel
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<OrderModel> Orders { get; set; } = new List<OrderModel>();

    }
}
