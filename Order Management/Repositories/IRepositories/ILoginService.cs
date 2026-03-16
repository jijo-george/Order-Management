using Order_Management.Models;

namespace Order_Management.Repositories.IRepositories
{
    public interface ILoginService
    {
        string GenerateJwtToken(string username);
        Task<bool> Login(UserModel userModel);
    }
}
