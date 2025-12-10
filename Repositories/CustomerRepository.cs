using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Models;

namespace QuanLiCafeSaaS.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public int BusinessID { get; set; }

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .Where(c => c.BusinessID == BusinessID)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerID == id && c.BusinessID == BusinessID);
        }
        public async Task AddAsync(Customer customer)
        {
            customer.BusinessID = BusinessID; // tự gán business hiện tại
            await _context.Customers.AddAsync(customer);
        }
        public async Task UpdateAsync(Customer customer)
        {
            var existing = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerID == customer.CustomerID && c.BusinessID == BusinessID);

            if (existing == null)
                throw new UnauthorizedAccessException("Không thể sửa khách hàng thuộc doanh nghiệp khác.");

            customer.BusinessID = BusinessID;
            _context.Customers.Update(customer);
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerID == id && c.BusinessID == BusinessID);

            if (customer == null)
                throw new UnauthorizedAccessException("Không thể xóa khách hàng thuộc doanh nghiệp khác.");

            _context.Customers.Remove(customer);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Customers
                .AnyAsync(c => c.CustomerID == id && c.BusinessID == BusinessID);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
