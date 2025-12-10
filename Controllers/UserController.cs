using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Models;
using QuanLiCafeSaaS.Repositories;
using QuanLiCafeSaaS.Controllers.Base;

namespace QuanLiCafeSaaS.Controllers
{
    public class UserController : AppControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;

        public UserController(IUserRepository userRepository, IRoleRepository roleRepository)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        }

        public async Task<IActionResult> Index()
        {
            _userRepository.BusinessID = BusinessID;
            var users = await _userRepository.GetAllAsync(includeRole: true);
            return RequireLogin(() =>
            {return View(users);});
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            _userRepository.BusinessID = BusinessID;
            var user = await _userRepository.GetByIdAsync(id.Value, includeRole: true);

            return RequireLogin(() =>
            {
            if (user == null) return NotFound();

                return View(user);
            });
        }
        public async Task<IActionResult> Create()
        {
            _roleRepository.BusinessID = BusinessID;
            var roles = await _roleRepository.GetAllAsync();
            return RequireLogin(() =>
            {
            ViewBag.RoleList = new SelectList(roles, "RoleID", "RoleName");
                return View();
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User user)
        {
            return await RequireLoginAsync(async () =>
            {
                if (ModelState.IsValid)
                {
                    int? adminId = HttpContext.Session.GetInt32("AdminID");
                    int? businessId = HttpContext.Session.GetInt32("BusinessID");
                    if (adminId == null)
                    {
                        TempData["Error"] = "Phiên đăng nhập của bạn đã hết hạn. Vui lòng đăng nhập lại.";
                        return RedirectToAction("Login", "Admin");
                    }

                    user.AdminID = adminId.Value;
                    user.BusinessID = BusinessID;
                    _userRepository.BusinessID = BusinessID;
                    await _userRepository.AddAsync(user);

                    TempData["Success"] = "Thêm nhân viên mới thành công!";
                    return RedirectToAction(nameof(Index));
                }
            
            _roleRepository.BusinessID = BusinessID;
            var roles = await _roleRepository.GetAllAsync();
            ViewBag.RoleList = new SelectList(roles, "RoleID", "RoleName", user.RoleID);
                return View(user);
            });
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            _userRepository.BusinessID = BusinessID;
            var user = await _userRepository.GetByIdAsync(id.Value);
            if (user == null) return NotFound();
            _roleRepository.BusinessID = BusinessID;
            var roles = await _roleRepository.GetAllAsync();
                return RequireLogin(() =>
                {
                    ViewBag.RoleList = new SelectList(roles, "RoleID", "RoleName", user.RoleID);
                    return View(user);
                });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User user)
        {
            if (id != user.UserID) return NotFound();
            return await RequireLoginAsync(async () =>
            {
            if (ModelState.IsValid)
            {
                try
                    {
                        _userRepository.BusinessID = BusinessID;
                    await _userRepository.UpdateAsync(user);
                    TempData["Success"] = "Cập nhật thông tin nhân viên thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                    {
                        _userRepository.BusinessID = BusinessID;
                    if (!await _userRepository.ExistsAsync(user.UserID))
                        return NotFound();
                    throw;
                }
            }
            _roleRepository.BusinessID = BusinessID;
            var roles = await _roleRepository.GetAllAsync();
            ViewBag.RoleList = new SelectList(roles, "RoleID", "RoleName", user.RoleID);
                return View(user);
            });
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            _userRepository.BusinessID = BusinessID;
            var user = await _userRepository.GetByIdAsync(id.Value, includeRole: true);
            return RequireLogin(() =>
            {
                if (user == null) return NotFound();

                return View(user);
            });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            return await RequireLoginAsync(async () =>
            {
            _userRepository.BusinessID = BusinessID;
            var canDelete = await _userRepository.CanDeleteAsync(id);
            if (!canDelete)
            {
                TempData["Error"] = "Không thể xóa nhân viên vì đang liên kết với bảng khác.";
                var user = await _userRepository.GetByIdAsync(id);
                return View(user);
            }
            
            await _userRepository.DeleteAsync(id);
            TempData["Success"] = "Xóa nhân viên thành công!";
                return RedirectToAction(nameof(Index));
            });
        }

        #region ROLE MANAGEMENT

        // GET: Roles
        public async Task<IActionResult> RoleIndex()
        {  
            _roleRepository.BusinessID = BusinessID;
            var roles = await _roleRepository.GetAllAsync();
            return RequireLogin(() =>
            {
                return View("~/Views/Roles/Index.cshtml", roles);
            });
        }

        // GET: Roles/Details/5
        public async Task<IActionResult> RoleDetails(int? id)
        {
            if (id == null) return NotFound();
            _roleRepository.BusinessID = BusinessID;
            var role = await _roleRepository.GetByIdAsync(id.Value);
            if (role == null) return NotFound();
            return RequireLogin(() =>
            {

                return View("~/Views/Roles/Details.cshtml", role);
            });
        }

        // GET: Roles/Create
        public IActionResult RoleCreate()
        {
            return RequireLogin(() =>
            {
                return View("~/Views/Roles/Create.cshtml");
            });
        }

        // POST: Roles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RoleCreate(Role role)
        {
            return await RequireLoginAsync(async () =>
            {
            if (ModelState.IsValid)
                {
                    _roleRepository.BusinessID = BusinessID;
                await _roleRepository.AddAsync(role);
                TempData["Success"] = "Thêm vai trò mới thành công!";
                return RedirectToAction(nameof(RoleIndex));
            }

                return View("~/Views/Roles/Create.cshtml", role);
            });
        }

        // GET: Roles/Edit/5
        public async Task<IActionResult> RoleEdit(int? id)
        {
            if (id == null) return NotFound();
            _roleRepository.BusinessID = BusinessID;
            var role = await _roleRepository.GetByIdAsync(id.Value);
            if (role == null) return NotFound();
            return RequireLogin(() =>
            {
                return View("~/Views/Roles/Edit.cshtml", role);
            });
        }

        // POST: Roles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RoleEdit(int id, Role role)
        {
            if (id != role.RoleID) return NotFound();
            return await RequireLoginAsync(async () =>
            {
            if (ModelState.IsValid)
            {
                try
                    {  
                        _roleRepository.BusinessID = BusinessID;
                    await _roleRepository.UpdateAsync(role);
                    TempData["Success"] = "Cập nhật vai trò thành công!";
                    return RedirectToAction(nameof(RoleIndex));
                }
                catch (DbUpdateConcurrencyException)
                    {
                        _roleRepository.BusinessID = BusinessID;
                    if (!await _roleRepository.ExistsAsync(role.RoleID))
                        return NotFound();
                    throw;
                }
            }

                return View("~/Views/Roles/Edit.cshtml", role);
            });
        }

        // GET: Roles/Delete/5
        public async Task<IActionResult> RoleDelete(int? id)
        {
            if (id == null) return NotFound();
            _roleRepository.BusinessID = BusinessID;
            var role = await _roleRepository.GetByIdAsync(id.Value);
            if (role == null) return NotFound();
            return RequireLogin(() =>
            {
                return View("~/Views/Roles/Delete.cshtml", role);
            });
        }

        // POST: Roles/Delete/5
        [HttpPost, ActionName("RoleDelete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RoleDeleteConfirmed(int id)
        {
            _userRepository.BusinessID = BusinessID;
            _roleRepository.BusinessID = BusinessID;
            var roleInUse = await _userRepository.IsRoleInUseAsync(id);
            var role = await _roleRepository.GetByIdAsync(id);

            if (roleInUse)
            {
                TempData["Error"] = "Không thể xóa vai trò vì đang được sử dụng trong bảng User!";
                return View("~/Views/Roles/Delete.cshtml", role);
            }

            if (role != null)
            {
                await _roleRepository.DeleteAsync(id);
                TempData["Success"] = "Xóa vai trò thành công!";
            }

            return RedirectToAction(nameof(RoleIndex));
        }

        #endregion

    }
}
