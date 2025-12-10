using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLiCafeSaaS.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public int BusinessID { get; set; }

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy toàn bộ sản phẩm của Business hiện tại
        public async Task<IEnumerable<Product>> GetProductsAsync(int businessId)
        {
            return await _context.Product
                .Where(p => p.BusinessID == businessId)
                .AsNoTracking()
                .ToListAsync();
        }

        // Thêm Order mới
        public async Task<int> CreateOrderAsync(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order.OrderID;
        }

        // Thêm chi tiết order
        public async Task AddOrderDetailsAsync(IEnumerable<OrderDetail> details)
        {
            foreach (var item in details)
            {
                await _context.Database.ExecuteSqlRawAsync(@"
                    INSERT INTO tblOrderDetail (OrderID, ProductID, Quantity, UnitPrice, Discount)
                    VALUES ({0}, {1}, {2}, {3}, {4})",
                    item.OrderID,
                    item.ProductID,
                    item.Quantity,
                    item.UnitPrice,
                    item.Discount
                );
            }
        }

        // Cập nhật tồn kho khi thanh toán
        public async Task UpdateStockAsync(IEnumerable<OrderDetail> details)
        {
            foreach (var item in details)
            {
                var product = await _context.Product.FindAsync(item.ProductID);
                if (product != null)
                {
                    product.CurrentStock -= item.Quantity;
                    if (product.CurrentStock < 0) product.CurrentStock = 0;
                    _context.Product.Update(product);
                }
            }
            await _context.SaveChangesAsync();
        }
    }
}
