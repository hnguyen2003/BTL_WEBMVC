using QuanLiCafeSaaS.Models;

namespace QuanLiCafeSaaS.Repositories
{
    public interface IAdminRepository
    {
        Task<Admin?> GetByUsernameAsync(string adminname);
        Task AddAsync(Admin admin);
        Task<bool> VerifyPasswordAsync(Admin admin, string plainPassword);
    }
}
