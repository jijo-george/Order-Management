using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Management.Models;
using Order_Management.Repositories.IRepositories;

namespace Order_Management.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> Create( OrderCreateModel model)
        {
            await _orderService.Create(model);
            return Ok();
        }

        
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _orderService.GetAll();
            return Ok(result);
        }
    }
}
