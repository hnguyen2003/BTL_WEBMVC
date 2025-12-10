using QuanLiCafeSaaS.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuanLiCafeSaaS.Repositories
{
    public interface IStockEntryRepository
    {
        int BusinessID { get; set; }
        Task<IEnumerable<StockEntry>> GetAllAsync();
        Task<StockEntry?> GetByIdAsync(int id);
        Task AddAsync(StockEntry entry);
        Task UpdateAsync(StockEntry entry);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}
