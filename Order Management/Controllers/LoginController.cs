using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Order_Management.Models;
using Order_Management.Repositories.IRepositories;
using System.Threading.Tasks;

namespace Order_Management.Controllers
{
    [ApiController]
    [Route("api/auth/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;
        public LoginController(ILoginService loginService) 
        { 
            _loginService = loginService;
        }

        [HttpPost]
        public async Task<ActionResult> Login(UserModel userModel)
        {
            bool result = await _loginService.Login(userModel);
            if (!result)
            {
                return Unauthorized();
            }
            var token = _loginService.GenerateJwtToken(userModel.UserName);
            return Ok(new { token });
        }
    }
}
