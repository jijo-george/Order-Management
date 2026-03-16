using Order_Management.Models;

namespace Order_Management.Repositories.IRepositories
{
    public interface IProductService
    {
        Task<bool> Create(ProductsModel productModel);

        Task<CommonResponseModel<ProductsModel>> Get(int id);
    }
}
