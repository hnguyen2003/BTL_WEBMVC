using QuanLiCafeSaaS.Models;

namespace QuanLiCafeSaaS.Repositories
{
    public interface IRoleRepository
    {
        int BusinessID { get; set; }
        Task<IEnumerable<Role>> GetAllAsync();
        Task<Role?> GetByIdAsync(int id);
        Task AddAsync(Role role);
        Task UpdateAsync(Role role);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
