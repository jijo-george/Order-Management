using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Management.Models;
using Order_Management.Repositories;
using Order_Management.Repositories.IRepositories;
using System.Threading.Tasks;

namespace Order_Management.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IOrderService _orderService;
        public CustomersController(ICustomerService customerService, IOrderService orderService)
        {
            _customerService = customerService;
            _orderService = orderService;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CustomerModel customerModel)
        {
            await _customerService.Create(customerModel);
            return Ok();
        }
        [HttpGet("{id}")]
        public ActionResult<CommonResponseModel<CustomerModel>> Get(int id)
        {
            var result = _customerService.Get(id);
            return Ok(result);
        }
        [HttpGet("GetAll")]
        public async Task<ActionResult<CommonResponseModel<CustomerModel>>> GeAll()
        {
            var result =await _customerService.GetAll();
            return Ok(result);
        }
        [HttpGet("{id}/orders")]
        public async Task<IActionResult> GetCustomerOrders(int id)
        {
            var result = await _orderService.GetCustomerOrders(id);
            return Ok(result);
        }
    }
}
