using Microsoft.EntityFrameworkCore;
using Order_Management.Data;
using Order_Management.Data.ApplicationDbContext;
using Order_Management.Models;
using Order_Management.Repositories.IRepositories;

namespace Order_Management.Repositories
{
    public class ProductService : IProductService
    {
        private readonly appDbContext _context;

        public ProductService(appDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Create(ProductsModel productModel)
        {
            try
            {
                var product = new Product
                {
                    ProductName = productModel.ProductName,
                    Price = productModel.Price
                };

                await _context.Products.AddAsync(product);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CommonResponseModel<ProductsModel>> Get(int id)
        {
            try
            {
                var result = await _context.Products
                            .Where(x => x.ProductId == id)
                            .FirstOrDefaultAsync();

                var response = new CommonResponseModel<ProductsModel>
                {
                    Status = true,
                    Data = new List<ProductsModel>
                {
                    new ProductsModel
                    {
                        ProductId = result.ProductId,
                        ProductName = result.ProductName,
                        Price = result.Price
                    }
                }
                };

                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
