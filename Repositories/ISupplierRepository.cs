using QuanLiCafeSaaS.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuanLiCafeSaaS.Repositories
{
    public interface ISupplierRepository
    {
        int BusinessID { get; set; }
        Task<IEnumerable<Supplier>> GetAllAsync();
        Task<Supplier> GetByIdAsync(int id);
        Task AddAsync(Supplier supplier);
        Task UpdateAsync(Supplier supplier);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}
