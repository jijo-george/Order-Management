using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Order_Management.Data.ApplicationDbContext;
using Order_Management.Models;
using Order_Management.Repositories.IRepositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Order_Management.Repositories
{
    public class LoginService : ILoginService
    {
        private readonly IConfiguration _config;
        private readonly appDbContext _context;
        public LoginService(IConfiguration config, appDbContext context) 
        {
            _config = config;
            _context = context;
        }
        public string GenerateJwtToken(string username)
        {
            var claims = new[] { new Claim(ClaimTypes.Name, username) };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); 

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30), 
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<bool> Login(UserModel userModel)
        {
            try
            {
                return await _context.Users.Where(x => x.UserName == userModel.UserName && x.Password == userModel.Password).AnyAsync();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
