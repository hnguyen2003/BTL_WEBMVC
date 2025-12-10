using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuanLiCafeSaaS.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public int BusinessID { get; set; }   

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Product
                .Where(p => p.BusinessID == BusinessID)
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Product
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductID == id && p.BusinessID == BusinessID);
        }

        public async Task AddAsync(Product product)
        {
            product.BusinessID = BusinessID;
            _context.Product.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            var existing = await _context.Product
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductID == product.ProductID);

            if (existing == null || existing.BusinessID != BusinessID)
                throw new UnauthorizedAccessException("Không có quyền chỉnh sửa sản phẩm này.");

            _context.Product.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Product
                .FirstOrDefaultAsync(p => p.ProductID == id && p.BusinessID == BusinessID);

            if (product != null)
            {
                _context.Product.Remove(product);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new UnauthorizedAccessException("Không có quyền xóa sản phẩm này.");
            }
        }

        public bool Exists(int id)
        {
            return _context.Product.Any(e => e.ProductID == id && e.BusinessID == BusinessID);
        }

        public async Task<IEnumerable<Product>> FilterAsync(int? categoryId, int? price, string? sign)
        {
            var query = _context.Product
                .Where(p => p.BusinessID == BusinessID) 
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryID == categoryId.Value);

            if (price.HasValue)
            {
                if (sign == "Bigger")
                    query = query.Where(p => p.Price > price.Value);
                else
                    query = query.Where(p => p.Price < price.Value);
            }

            return await query.ToListAsync();
        }
    }
}
