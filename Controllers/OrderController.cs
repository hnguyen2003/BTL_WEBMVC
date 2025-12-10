using Microsoft.AspNetCore.Mvc;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Helpers;
using QuanLiCafeSaaS.Models;
using QuanLiCafeSaaS.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLiCafeSaaS.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrderRepository _orderRepo;
        private readonly ApplicationDbContext _context;
        private const string CART_KEY = "Cart";

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
            _orderRepo = new OrderRepository(context);
        }

        // Hiển thị danh sách sản phẩm dạng GridView
        public async Task<IActionResult> ProductGrid()
        {
            int? businessId = HttpContext.Session.GetInt32("BusinessID");
            if (businessId == null)
            {
                TempData["ErrorMessage"] = "Phiên làm việc đã hết. Vui lòng đăng nhập lại.";
                return RedirectToAction("Login", "LogInSignUp");
            }

            var products = await _orderRepo.GetProductsAsync(businessId.Value);
            var availableProducts = products.Where(p => p.CurrentStock > 0);
            return View(products);
        }

        // AJAX - Thêm sản phẩm vào giỏ hàng
        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            var cart = HttpContext.Session.GetObject<List<OrderDetail>>(CART_KEY) ?? new List<OrderDetail>();

            var product = _context.Product.FirstOrDefault(p => p.ProductID == productId);
            if (product == null)
                return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });

            // Kiểm tra còn hàng không
            if (product.CurrentStock <= 0)
                return Json(new { success = false, message = "Sản phẩm đã hết hàng!" });

            var existing = cart.FirstOrDefault(c => c.ProductID == productId);

            if (existing != null)
            {
                // Kiểm tra nếu số lượng trong giỏ vượt quá tồn kho
                if (existing.Quantity >= product.CurrentStock)
                {
                    return Json(new { success = false, message = "Không thể thêm quá số lượng tồn kho!" });
                }

                existing.Quantity++;
            }
            else
            {
                // Thêm mới nếu còn hàng
                cart.Add(new OrderDetail
                {
                    ProductID = product.ProductID,
                    Quantity = 1,
                    UnitPrice = product.Price,
                    Discount = product.DiscountPercent
                });
            }

            HttpContext.Session.SetObject(CART_KEY, cart);

            return Json(new { success = true, count = cart.Sum(c => c.Quantity) });
        }


        // Hiển thị giỏ hàng
        public IActionResult Cart()
        {
            var cart = HttpContext.Session.GetObject<List<OrderDetail>>(CART_KEY) ?? new List<OrderDetail>();
            return View(cart);
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session.GetObject<List<OrderDetail>>(CART_KEY);
            if (cart == null || !cart.Any())
                return RedirectToAction("Cart");

            var item = cart.FirstOrDefault(c => c.ProductID == productId);
            if (item != null)
            {
                cart.Remove(item);
                HttpContext.Session.SetObject(CART_KEY, cart); // cập nhật lại session
            }

            return RedirectToAction("Cart");
        }

        // Thanh toán
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var cart = HttpContext.Session.GetObject<List<OrderDetail>>(CART_KEY);
            if (cart == null || !cart.Any())
                return RedirectToAction("ProductGrid");

            int? businessId = HttpContext.Session.GetInt32("BusinessID");
            int? userId = HttpContext.Session.GetInt32("UserID");

            // Nếu chưa đăng nhập hoặc session mất, trả về trang đăng nhập
            if (businessId == null || userId == null)
            {
                TempData["Error"] = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                return RedirectToAction("SignIn", "LoginSignUp");
    }
            var order = new Order
            {
                OrderDate = DateTime.Now,
                BusinessID = businessId.Value,
                UserID = userId.Value,
                TotalAmount = cart.Sum(c => c.UnitPrice * c.Quantity),
                FinalAmount = cart.Sum(c => c.UnitPrice * c.Quantity * (1 - c.Discount / 100))
            };

            // Tạo Order + chi tiết
            int orderId = await _orderRepo.CreateOrderAsync(order);
            foreach (var item in cart)
                item.OrderID = orderId;

            await _orderRepo.AddOrderDetailsAsync(cart);

            // Xóa session giỏ hàng
            HttpContext.Session.Remove(CART_KEY);
            TempData["Success"] = "Thanh toán thành công!";

            return RedirectToAction("ProductGrid");
        }
    }
}
