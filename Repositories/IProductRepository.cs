using QuanLiCafeSaaS.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuanLiCafeSaaS.Repositories
{
    public interface IProductRepository
    {
        int BusinessID { get; set; }
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
        bool Exists(int id);
        Task<IEnumerable<Product>> FilterAsync(int? categoryId, int? price, string? sign);
    }
}
