using QuanLiCafeSaaS.Models;

namespace QuanLiCafeSaaS.Repositories
{
    public interface IUserRepository
    {
        int BusinessID { get; set; }
        Task<IEnumerable<User>> GetAllAsync(bool includeRole = false);
        Task<User?> GetByIdAsync(int id, bool includeRole = false);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> CanDeleteAsync(int id);
        Task<bool> IsRoleInUseAsync(int roleId);
        Task<User?> GetByUsernameAsync(string username);
        Task<bool> VerifyPasswordAsync(User user, string password);
    }
}
