using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Management.Models;
using Order_Management.Repositories.IRepositories;

namespace Order_Management.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductsModel productModel)
        {
            await _productService.Create(productModel);
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CommonResponseModel<ProductsModel>>> Get(int id)
        {
            var result = await _productService.Get(id);
            return Ok(result);
        }
    }
}
