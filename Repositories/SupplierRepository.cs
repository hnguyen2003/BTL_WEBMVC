using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Models;

namespace QuanLiCafeSaaS.Repositories
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly ApplicationDbContext _context;
        public int BusinessID { get; set; }

        public SupplierRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Supplier>> GetAllAsync()
        {
            return await _context.Suppliers
                .Where(s => s.BusinessID == BusinessID)
                .ToListAsync();
        }

        public async Task<Supplier?> GetByIdAsync(int id)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierID == id && s.BusinessID == BusinessID);
        }

        public async Task AddAsync(Supplier supplier)
        {
            // Gán BusinessID nếu chưa có
            supplier.BusinessID = BusinessID;
            await _context.Suppliers.AddAsync(supplier);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Supplier supplier)
        {
            var existing = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierID == supplier.SupplierID && s.BusinessID == BusinessID);

            if (existing == null)
                throw new UnauthorizedAccessException("Không có quyền sửa nhà cung cấp này.");

            _context.Entry(existing).CurrentValues.SetValues(supplier);
            _context.Entry(existing).Property(s => s.BusinessID).IsModified = false;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierID == id && s.BusinessID == BusinessID);

            if (supplier == null)
                throw new UnauthorizedAccessException("Không có quyền xóa nhà cung cấp này.");

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
        }
        
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Suppliers
                .AnyAsync(s => s.SupplierID == id && s.BusinessID == BusinessID);
        }
    }
}
