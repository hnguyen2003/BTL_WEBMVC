using QuanLiCafeSaaS.Models;

namespace QuanLiCafeSaaS.Repositories
{
    public interface ICustomerRepository
    {
        int BusinessID { get; set; }

        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);
        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task SaveAsync();
    }
}
