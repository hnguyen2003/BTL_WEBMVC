using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Models;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Controllers.Base;

namespace QuanLiCafeSaaS.Controllers
{
    public class CategoriesController : AppControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            //return View(await _context.Categories.ToListAsync());
            return RequireLogin(() =>
            {
                var list = _context.Categories
                    .Where(c => c.BusinessID == BusinessID)
                    .OrderBy(c => c.CategoryName)
                    .ToList();
                return View(list);
            });
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(m => m.CategoryID == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            return RequireLogin(() => View());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryID,CategoryName")] Category category)
        {
            return RequireLogin(() =>
            {
                if (ModelState.IsValid)
                {
                    category.BusinessID = BusinessID;
                    _context.Add(category);
                    _context.SaveChanges();
                    TempData["Success"] = "Thêm danh mục mới thành công!";
                    return RedirectToAction(nameof(Index));
                }
                return View(category);
            });
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            return RequireLogin(() =>
            {
                if (id == null) return NotFound();

                var category = _context.Categories
                    .FirstOrDefault(c => c.CategoryID == id && c.BusinessID == BusinessID);

                if (category == null)
                {
                    TempData["Error"] = "Không tìm thấy danh mục hoặc bạn không có quyền sửa.";
                    return RedirectToAction(nameof(Index));
                }

                return View(category);
            });
        }

        // POST: Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Category formModel)
        {
            return RequireLogin(() =>
            {
                var category = _context.Categories
                    .FirstOrDefault(c => c.CategoryID == id && c.BusinessID == BusinessID);

                if (category == null)
                {
                    TempData["Error"] = "Bạn không có quyền sửa danh mục này.";
                    return RedirectToAction(nameof(Index));
                }

                if (ModelState.IsValid)
                {
                    category.CategoryName = formModel.CategoryName;
                    _context.SaveChanges();
                    TempData["Success"] = "Cập nhật danh mục thành công!";
                    return RedirectToAction(nameof(Index));
                }

                return View(formModel);
            });
        }

        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            return RequireLogin(() =>
            {
                if (id == null) return NotFound();

                var category = _context.Categories
                    .FirstOrDefault(c => c.CategoryID == id && c.BusinessID == BusinessID);
                if (category == null)
                {
                    TempData["Error"] = "Không tìm thấy danh mục hoặc bạn không có quyền xóa.";
                    return RedirectToAction(nameof(Index));
                }
                return View(category);
            });
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            return RequireLogin(() =>
            {
            var category = _context.Categories
                .FirstOrDefault(c => c.CategoryID == id && c.BusinessID == BusinessID);
            if (category == null)
            {
                TempData["Error"] = "Không tìm thấy danh mục hoặc bạn không có quyền xóa.";
                return RedirectToAction(nameof(Index));
            }
            var hasProduct = _context.Product.Any(p => p.CategoryID == id);
            if (hasProduct)
            {
                TempData["Error"] = "Không thể xóa vì danh mục này vẫn có sản phẩm!";
                return RedirectToAction(nameof(Index));
            }

            _context.Categories.Remove(category);
            _context.SaveChanges();
            TempData["Success"] = "Xóa danh mục thành công!";
            return RedirectToAction(nameof(Index));
            });          
        }
    }
}
