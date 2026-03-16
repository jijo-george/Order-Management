using Order_Management.Models;

namespace Order_Management.Repositories.IRepositories
{
    public interface ICustomerService
    {
        Task<bool> Create(CustomerModel customerModel);
        Task<CommonResponseModel<CustomerModel>> Get(int id);
        Task<CommonResponseModel<CustomerModel>> GetAll();
    }
}
