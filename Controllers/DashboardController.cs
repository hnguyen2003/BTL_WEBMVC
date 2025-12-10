using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLiCafeSaaS.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate)
        {
            // 🔹 Lấy BusinessID từ session
            int? businessId = HttpContext.Session.GetInt32("BusinessID");
            if (businessId == null)
            {
                TempData["ErrorMessage"] = "Không xác định được doanh nghiệp!";
                return RedirectToAction("Login", "LogInSignUp");
            }

            // 🔹 Nếu không truyền vào => mặc định lấy tháng hiện tại
            startDate ??= new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            endDate ??= DateTime.Now;

            // 🔹 Đảm bảo startDate <= endDate
            if (startDate > endDate)
            {
                var temp = startDate;
                startDate = endDate;
                endDate = temp;
            }

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");

            // 🔹 Lấy dữ liệu đơn hàng trong khoảng thời gian
            var orderDetails = await _context.OrderDetails
                .Include(d => d.Order)
                .Where(d => d.Order.BusinessID == businessId
                            && d.Order.OrderDate >= startDate
                            && d.Order.OrderDate <= endDate)
                .ToListAsync();

            // 🔹 Lấy dữ liệu nhập hàng (StockEntryDetail) trong cùng kỳ
            var stockDetails = await _context.StockEntryDetails
                .Include(d => d.StockEntry)
                .Where(d => d.StockEntry.BusinessID == businessId
                            && d.StockEntry.EntryDate >= startDate
                            && d.StockEntry.EntryDate <= endDate)
                .ToListAsync();

            decimal totalRevenue = orderDetails.Sum(d => d.Quantity * d.UnitPrice);
            decimal totalCost = stockDetails.Sum(d => d.Quantity * d.CostPrice);
            decimal profit = totalRevenue - totalCost;

            // 🔹 Tính doanh thu theo từng ngày
            var revenueByDate = orderDetails
                .GroupBy(d => d.Order.OrderDate.Date)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.Quantity * x.UnitPrice)
                );

            // 🔹 Tính chi phí theo từng ngày
            var costByDate = stockDetails
                .GroupBy(d => d.StockEntry.EntryDate.Date)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.Quantity * x.CostPrice)
                );

            // 🔹 Tạo danh sách đầy đủ các ngày từ startDate đến endDate
            var chartData = new List<object>();
            for (var date = startDate.Value.Date; date <= endDate.Value.Date; date = date.AddDays(1))
            {
                decimal revenue = revenueByDate.ContainsKey(date) ? revenueByDate[date] : 0;
                decimal cost = costByDate.ContainsKey(date) ? costByDate[date] : 0;
                decimal dailyProfit = revenue - cost;

                chartData.Add(new
                {
                    Date = date.ToString("dd/MM"),
                    Revenue = revenue,
                    Cost = cost,
                    Profit = dailyProfit
                });
            }

            ViewBag.ChartJson = System.Text.Json.JsonSerializer.Serialize(chartData);
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TotalCost = totalCost;
            ViewBag.Profit = profit;

            return View();
        }
    }
}
