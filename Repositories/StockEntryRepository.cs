using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLiCafeSaaS.Repositories
{
    public class StockEntryRepository : IStockEntryRepository
    {
        private readonly ApplicationDbContext _context;

        public int BusinessID { get; set; }

        public StockEntryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StockEntry>> GetAllAsync()
        {
            return await _context.StockEntries
                .Include(e => e.Supplier)
                .Where(e => e.BusinessID == BusinessID)
                .AsNoTracking()
                .OrderByDescending(e => e.EntryDate)
                .ToListAsync();
        }

        public async Task<StockEntry?> GetByIdAsync(int id)
        {
            return await _context.StockEntries
                .Include(e => e.Supplier)
                .Include(e => e.StockEntryDetails)
                    .ThenInclude(d => d.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.StockEntryID == id && e.BusinessID == BusinessID);
        }

        public async Task AddAsync(StockEntry entry)
        {
            entry.BusinessID = BusinessID; 
            await _context.StockEntries.AddAsync(entry);

            if (entry.StockEntryDetails != null && entry.StockEntryDetails.Any())
            {
                foreach (var detail in entry.StockEntryDetails)
                {
                    _context.Entry(detail).State = EntityState.Added;
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(StockEntry entry)
        {
            var existing = await _context.StockEntries
                .FirstOrDefaultAsync(e => e.StockEntryID == entry.StockEntryID && e.BusinessID == BusinessID);

            if (existing == null)
                throw new UnauthorizedAccessException("Không có quyền sửa phiếu nhập này.");

            _context.Entry(existing).CurrentValues.SetValues(entry);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entry = await _context.StockEntries
                .FirstOrDefaultAsync(e => e.StockEntryID == id && e.BusinessID == BusinessID);

            if (entry == null)
                throw new UnauthorizedAccessException("Không có quyền xóa phiếu nhập này.");

            _context.StockEntries.Remove(entry);
            await _context.SaveChangesAsync();
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.StockEntries
                .AnyAsync(e => e.StockEntryID == id && e.BusinessID == BusinessID);
        }
    }
}
