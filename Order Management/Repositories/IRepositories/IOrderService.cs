using Order_Management.Models;

namespace Order_Management.Repositories.IRepositories
{
    public interface IOrderService
    {
        Task<bool> Create(OrderCreateModel model);

        Task<List<OrderModel>> GetAll();

        Task<List<OrderModel>> GetCustomerOrders(int customerId);
    }
}
