using QuanLiCafeSaaS.Models;

namespace QuanLiCafeSaaS.Repositories
{
    public interface IOrderRepository
    {
        int BusinessID { get; set; }

        Task<IEnumerable<Product>> GetProductsAsync(int businessId);
        Task<int> CreateOrderAsync(Order order);
        Task AddOrderDetailsAsync(IEnumerable<OrderDetail> details);
        Task UpdateStockAsync(IEnumerable<OrderDetail> details);
        
    }
}
