using Microsoft.EntityFrameworkCore;
using Order_Management.Data;
using Order_Management.Data.ApplicationDbContext;
using Order_Management.Models;
using Order_Management.Repositories.IRepositories;

namespace Order_Management.Repositories
{
    public class CustomerService :ICustomerService
    {
        private readonly appDbContext _context;
        public CustomerService(appDbContext context) 
        {
            _context = context;
        }

        public async Task<bool> Create(CustomerModel customerModel)
        {
            try
            {
                var customer = new Customer
                {
                    Name = customerModel.Name,
                    Email = customerModel.Email,
                    Orders = new List<Order>()
                };

                await _context.Customers.AddAsync(customer);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CommonResponseModel<CustomerModel>> Get(int id)
        {
            try
            {
                var result = _context.Customers
                             .Where(x => x.CustomerId == id)
                             .FirstOrDefault();

                var response = new CommonResponseModel<CustomerModel>
                {
                    Status = true,
                    Data = new List<CustomerModel>
                    {
                        new CustomerModel { 
                            CustomerId = result.CustomerId,
                        Name = result.Name},
                        
                    }
                };

                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CommonResponseModel<CustomerModel>> GetAll()
        {
            var result = await _context.Customers.ToListAsync();
            var res = new CommonResponseModel<CustomerModel>
            {
                Status = true,
                Data = result.Select(x => new CustomerModel 
                {  
                    CustomerId =x.CustomerId,
                    Name=x.Name
                }).ToList(),
            };
            return res;
        }
    }
}
