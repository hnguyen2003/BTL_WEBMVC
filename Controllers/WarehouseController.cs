using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLiCafeSaaS.Models;
using QuanLiCafeSaaS.Repositories;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Controllers.Base;

namespace QuanLiCafeSaaS.Controllers
{
    public class WarehouseController : AppControllerBase
    {
        private readonly IStockEntryRepository _repo;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IProductRepository _productRepository;

        public WarehouseController(IStockEntryRepository repo, ISupplierRepository supplierRepository, IProductRepository productRepository)
        {
            _repo = repo;
            _supplierRepository = supplierRepository;
            _productRepository = productRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Import()
        {
            _supplierRepository.BusinessID = BusinessID;
            _productRepository.BusinessID = BusinessID;
            ViewBag.Suppliers = await _supplierRepository.GetAllAsync();
            ViewBag.Products = await _productRepository.GetAllAsync();
            return RequireLogin(() =>
             {
                 return View();
             });
        }

        [HttpPost]
        public async Task<IActionResult> Import(StockEntry entry)
        {
            Console.WriteLine($"SupplierID: {entry.SupplierID}");
            Console.WriteLine($"Details: {entry.StockEntryDetails?.Count}");
            return await RequireLoginAsync(async () =>
            {
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine(error.ErrorMessage);
            }
            if (ModelState.IsValid)
            {
                entry.UserID = CurrentUserID ?? CurrentAdminID ?? throw new UnauthorizedAccessException("Không xác định được người thực hiện nhập hàng.");
                _repo.BusinessID = BusinessID;
                await _repo.AddAsync(entry);
                await _repo.SaveAsync();
                return RedirectToAction("ImportList");
            }
                _supplierRepository.BusinessID = BusinessID;
                _productRepository.BusinessID = BusinessID;
            ViewBag.Suppliers = _supplierRepository.GetAllAsync().Result;
            ViewBag.Products = _productRepository.GetAllAsync().Result;
                return View(entry);
            });
        }

        public async Task<IActionResult> ImportList()
        {
            _repo.BusinessID = BusinessID;
            var entries = await _repo.GetAllAsync();
            return RequireLogin(() =>
            {
                return View(entries);
            });
        }

        [HttpGet]
        public async Task<IActionResult> LoadProductRow(int index)
        {
            ViewBag.Index = index;
            _productRepository.BusinessID = BusinessID;
            ViewBag.Products = await _productRepository.GetAllAsync();
            return PartialView("_StockEntryRow", new StockEntryDetail());
        }


        // --- QUẢN LÝ NHÀ CUNG CẤP ---

        // Danh sách nhà cung cấp
        public async Task<IActionResult> Suppliers()
        {
            _supplierRepository.BusinessID = BusinessID;
            var suppliers = await _supplierRepository.GetAllAsync();
            return RequireLogin(() =>
            {
                return View(suppliers);
            });
        }

        // Thêm mới
        public IActionResult CreateSupplier()
        {
            return RequireLogin(() =>
             {
                 return View();
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSupplier(Supplier supplier)
        {
            return await RequireLoginAsync(async () =>
            {
            if (ModelState.IsValid)
                {
                _supplierRepository.BusinessID = BusinessID;
                await _supplierRepository.AddAsync(supplier);
                await _supplierRepository.SaveAsync();
                return RedirectToAction(nameof(Suppliers));
            }
                return View(supplier);
            });
        }

        // Sửa
        public async Task<IActionResult> EditSupplier(int id)
        {
            _supplierRepository.BusinessID = BusinessID;
            var supplier = await _supplierRepository.GetByIdAsync(id);
            if (supplier == null)
                return NotFound();
            return RequireLogin(() =>
            {
                return View(supplier);
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSupplier(Supplier supplier)
        {
            return await RequireLoginAsync(async () =>
            {
            if (ModelState.IsValid)
                {
                _supplierRepository.BusinessID = BusinessID;
                await _supplierRepository.UpdateAsync(supplier);
                await _supplierRepository.SaveAsync();
                return RedirectToAction(nameof(Suppliers));
            }
                return View(supplier);
            });
        }

        // Xóa
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            _supplierRepository.BusinessID = BusinessID;
            var supplier = await _supplierRepository.GetByIdAsync(id);
            if (supplier == null)
                return NotFound();
            return RequireLogin(() =>
            {
            return View(supplier);
            });
        }

        [HttpPost, ActionName("DeleteSupplier")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSupplierConfirmed(int id)
        {
            _supplierRepository.BusinessID = BusinessID;
            await _supplierRepository.DeleteAsync(id);
            await _supplierRepository.SaveAsync();
            return RedirectToAction(nameof(Suppliers));
        }

        [HttpGet]
        public async Task<IActionResult> Check()
        {
            _productRepository.BusinessID = BusinessID;
            var products = await _productRepository.GetAllAsync();
            return await RequireLoginAsync(async () =>
            {
            var viewModel = products.Select(p => new ProductStockViewModel
            {
                ProductID = p.ProductID,
                Name = p.Name,
                CurrentStock = p.CurrentStock,
                Price = p.Price,
                DiscountPercent = p.DiscountPercent,
                ImageURL = p.ImageURL,
                CategoryName = p.Category?.CategoryName ?? "Chưa phân loại",
                Status = GetStockStatus(p.CurrentStock)
            });

                return View(viewModel);
            });
        }

        private string GetStockStatus(int stock)
        {
            if (stock == 0) return "Hết hàng";
            if (stock < 10) return "Sắp hết";
            return "Đủ dùng";
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            _repo.BusinessID = BusinessID;
            _productRepository.BusinessID = BusinessID;
            var entry = await _repo.GetByIdAsync(id);
            if (entry == null) return NotFound();
            return await RequireLoginAsync(async () =>
            {
            if (!entry.IsApproved)
            {
                // Lấy chi tiết sản phẩm
                foreach (var d in entry.StockEntryDetails)
                {
                    var product = await _productRepository.GetByIdAsync(d.ProductID);
                    if (product != null)
                    {
                        product.CurrentStock += d.Quantity;
                        await _productRepository.UpdateAsync(product);
                    }
                }

                entry.IsApproved = true;
                await _repo.UpdateAsync(entry);
                await _repo.SaveAsync();
            }

                return RedirectToAction(nameof(ImportList));
            });
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            _repo.BusinessID = BusinessID;
            var entry = await _repo.GetByIdAsync(id);
            if (entry == null) return NotFound();
            return await RequireLoginAsync(async () =>
            {
            if (!entry.IsApproved)
            {
                // Ghi chú hoặc đánh dấu trạng thái bị từ chối (tùy yêu cầu)
                entry.Notes = (entry.Notes ?? "") + " [ĐÃ TỪ CHỐI]";
                await _repo.UpdateAsync(entry);
                await _repo.SaveAsync();
            }

                return RedirectToAction(nameof(ImportList));
            });
        }

    }

    public class ProductStockViewModel
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public int CurrentStock { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public string? ImageURL { get; set; }
        public string CategoryName { get; set; }
        public string Status { get; set; }
    }
}
