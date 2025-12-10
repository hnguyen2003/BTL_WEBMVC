using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Models;
using QuanLiCafeSaaS.Repositories;
using QuanLiCafeSaaS.Controllers.Base;

namespace QuanLiCafeSaaS.Controllers
{
    public class ProductController : AppControllerBase
    {
        private readonly IProductRepository _productRepo;
        private readonly ApplicationDbContext _context;

        public ProductController(IProductRepository productRepo, ApplicationDbContext context)
        {
            _productRepo = productRepo;
            _context = context;
        }

        // GET: Product
        public async Task<IActionResult> Index()
        {
            return await RequireLoginAsync(async () =>
            {
                _productRepo.BusinessID = BusinessID;
            var products = await _productRepo.GetAllAsync();
                return View(products);
            });
        }

        // GET: Product/Create
        public IActionResult Create()
        {
            return RequireLogin(() =>
            {
                ViewBag.Categories = new SelectList(_context.Categories, "CategoryID", "CategoryName");
                return View();
            });
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile imageFile)
        {
            return await RequireLoginAsync(async () =>
                {
                ModelState.Remove(nameof(Product.ImageURL));
                ViewBag.Categories = new SelectList(_context.Categories, "CategoryID", "CategoryName", product.CategoryID);

                // Kiểm tra riêng ảnh trước
                if (imageFile == null || imageFile.Length == 0)
                {
                    ModelState.AddModelError("ImageURL", "Vui lòng chọn ảnh sản phẩm.");
                }
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
                if (ModelState.IsValid)
                {
                    // Upload ảnh
                    var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    Directory.CreateDirectory(uploadDir);
                    var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadDir, fileName);

                    try
                    {
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("ImageURL", $"Không thể lưu ảnh: {ex.Message}");
                        return View(product);
                    }

                        product.ImageURL = "/images/" + fileName;
                    _productRepo.BusinessID = BusinessID;
                    await _productRepo.AddAsync(product);

                    TempData["SuccessMessage"] = "Sản phẩm đã được thêm thành công!";
                    return RedirectToAction(nameof(Index));
                }

                    // Nếu có lỗi validation, hiển thị lại form cùng dữ liệu
                    return View(product);
            });
        }

        /*[HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            ViewBag.Categories = new SelectList(_context.Categories, "CategoryID", "CategoryName", product.CategoryID);
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine(error.ErrorMessage);
            }
            if (ModelState.IsValid)
            {
                _context.Product.Add(product);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Thêm sản phẩm mới thành công!";
                return RedirectToAction("Index");
            }
            else
            { Alert("Có lỗi xảy ra khi thêm sản phẩm. Vui lòng kiểm tra lại thông tin."); }

            ViewBag.CategoryList = new SelectList(_context.Categories.ToList(), "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }*/

        public void Alert(string message, string type = "info")
        {
            TempData["AlertMessage"] = message;
            TempData["AlertType"] = type; // success, error, warning, info
        }

        

        // GET: Product/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            _productRepo.BusinessID = BusinessID;
            var product = await _productRepo.GetByIdAsync(id);
                if (product == null) return NotFound();
            return RequireLogin(() =>
            {
                ViewBag.Categories = new SelectList(_context.Categories, "CategoryID", "CategoryName", product.CategoryID);
                return View(product);
            });
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if (id != product.ProductID) return NotFound();

            return await RequireLoginAsync(async () =>
            {
                _productRepo.BusinessID = BusinessID;
                var existingProduct = await _productRepo.GetByIdAsync(id);
                if (existingProduct == null) return NotFound();

                // Chỉ cập nhật các giá trị không rỗng
                if (!string.IsNullOrWhiteSpace(product.Name))
                    existingProduct.Name = product.Name;

                if (product.Price > 0)
                    existingProduct.Price = product.Price;

                if (product.DiscountPercent >= 0)
                    existingProduct.DiscountPercent = product.DiscountPercent;

                if (product.CurrentStock >= 0)
                    existingProduct.CurrentStock = product.CurrentStock;

                if (!string.IsNullOrWhiteSpace(product.Description))
                    existingProduct.Description = product.Description;

                if (product.CategoryID > 0)
                    existingProduct.CategoryID = product.CategoryID;

                // Nếu có ảnh mới thì upload
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    Directory.CreateDirectory(uploadDir);
                    var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    existingProduct.ImageURL = "/images/" + fileName;
                }

                await _productRepo.UpdateAsync(existingProduct);

                TempData["SuccessMessage"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            });
        }

        // GET: Product/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            _productRepo.BusinessID = BusinessID;
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return NotFound();
            return RequireLogin(() =>
            {
                return View(product);
            });
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            _productRepo.BusinessID = BusinessID;
            await _productRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Filter_Items(int? mh, int? gia, string sign)
        {
            return await RequireLoginAsync(async () =>
            {
                _productRepo.BusinessID = BusinessID;
            var products = await _productRepo.FilterAsync(mh, gia, sign);

            ViewBag.mh = mh;
            ViewBag.gia = gia;
            ViewBag.sign = sign;

                return View("Index", products);
            });
        }
    }
}
