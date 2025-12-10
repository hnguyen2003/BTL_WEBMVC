using Microsoft.AspNetCore.Mvc;
using QuanLiCafeSaaS.Controllers.Base;
using QuanLiCafeSaaS.Models;
using QuanLiCafeSaaS.Repositories;
using System.Text.RegularExpressions;

namespace QuanLiCafeSaaS.Controllers
{
    public class CustomerController : AppControllerBase
    {
        private readonly ICustomerRepository _customerRepo;

        public CustomerController(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        public async Task<IActionResult> Index()
        {
            return await RequireLoginAsync(async () =>
            {
                _customerRepo.BusinessID = BusinessID;
                var customers = await _customerRepo.GetAllAsync();
                return View(customers);
            });
        }

        [HttpGet]
        public async Task<IActionResult> Search(string p1, string p2)
        {
            return await RequireLoginAsync(async () =>
            {
                ViewBag.P1 = p1;
                ViewBag.P2 = p2;

                var validationErrors = new List<string>();

                if (!string.IsNullOrWhiteSpace(p2))
                {
                    if (p2.Length < 3)
                    {
                        validationErrors.Add("Họ tên phải có ít nhất 3 ký tự!");
                    }

                    if (Regex.IsMatch(p2, @"\d"))
                    {
                        validationErrors.Add("Họ tên không được chứa chữ số!");
                    }
                }

                if (validationErrors.Any())
                {
                    ViewBag.ValidationErrors = validationErrors;
                    _customerRepo.BusinessID = BusinessID;
                    var allCustomers = await _customerRepo.GetAllAsync();
                    return View("Index", allCustomers);
                }

                _customerRepo.BusinessID = BusinessID;
                var customers = await _customerRepo.GetAllAsync();

                if (!string.IsNullOrWhiteSpace(p1))
                {
                    customers = customers.Where(c => 
                        !string.IsNullOrEmpty(c.Phone) && 
                        c.Phone.Contains(p1, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                if (!string.IsNullOrWhiteSpace(p2))
                {
                    customers = customers.Where(c => 
                        c.FullName.Contains(p2, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                if (customers.Any())
                {
                    TempData["SearchMessage"] = $"Tìm thấy {customers.Count()} khách hàng";
                }
                else
                {
                    TempData["SearchMessage"] = "Không tìm thấy khách hàng nào phù hợp";
                }

                return View("Index", customers);
            });
        }

        public async Task<IActionResult> Details(int id)
        {
            return await RequireLoginAsync(async () =>
            {
                _customerRepo.BusinessID = BusinessID;
                var customer = await _customerRepo.GetByIdAsync(id);
                if (customer == null) return NotFound();
                return View(customer);
            });
        }

        public IActionResult Create()
        {
            return RequireLogin(() => View());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            return await RequireLoginAsync(async () =>
            {
                if (!ModelState.IsValid)
                    return View(customer);

                _customerRepo.BusinessID = BusinessID;
                await _customerRepo.AddAsync(customer);
                await _customerRepo.SaveAsync();

                TempData["SuccessMessage"] = "Thêm khách hàng thành công!";
                return RedirectToAction(nameof(Index));
            });
        }

        public async Task<IActionResult> Edit(int id)
        {
            return await RequireLoginAsync(async () =>
            {
                _customerRepo.BusinessID = BusinessID;
                var customer = await _customerRepo.GetByIdAsync(id);
                if (customer == null) return NotFound();
                return View(customer);
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            return await RequireLoginAsync(async () =>
            {
                if (id != customer.CustomerID) return BadRequest();
                if (!ModelState.IsValid) return View(customer);

                _customerRepo.BusinessID = BusinessID;
                await _customerRepo.UpdateAsync(customer);
                await _customerRepo.SaveAsync();

                TempData["SuccessMessage"] = "Cập nhật khách hàng thành công!";
                return RedirectToAction(nameof(Index));
            });
        }

        public async Task<IActionResult> Delete(int id)
        {
            return await RequireLoginAsync(async () =>
            {
                _customerRepo.BusinessID = BusinessID;
                var customer = await _customerRepo.GetByIdAsync(id);
                if (customer == null) return NotFound();
                return View(customer);
            });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            return await RequireLoginAsync(async () =>
            {
                _customerRepo.BusinessID = BusinessID;
                await _customerRepo.DeleteAsync(id);
                await _customerRepo.SaveAsync();

                TempData["SuccessMessage"] = "Xóa khách hàng thành công!";
                return RedirectToAction(nameof(Index));
            });
        }
    }
}