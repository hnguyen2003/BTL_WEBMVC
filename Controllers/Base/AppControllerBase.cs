using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace QuanLiCafeSaaS.Controllers.Base
{
    public abstract class AppControllerBase : Controller
    {
        protected int? CurrentAdminID => HttpContext.Session.GetInt32("AdminID");
        protected int? CurrentUserID => HttpContext.Session.GetInt32("UserID");
        protected string UserType => HttpContext.Session.GetString("UserType");

        protected string CurrentName =>
            HttpContext.Session.GetString("FullName")
            ?? HttpContext.Session.GetString("AdminName")
            ?? "Unknown";

        protected int BusinessID
        {
            get
            {
                var id = HttpContext.Session.GetInt32("BusinessID");
                if (!id.HasValue)
                    throw new UnauthorizedAccessException("Thiếu BusinessID. Vui lòng đăng nhập lại.");
                return id.Value;
            }
        }

        protected bool IsLoggedIn => CurrentAdminID.HasValue || CurrentUserID.HasValue;

        protected IActionResult RequireLogin(Func<IActionResult> action)
        {
            if (!IsLoggedIn)
            {
                TempData["Error"] = "Vui lòng đăng nhập để tiếp tục.";
                return RedirectToAction("SignIn", "LogInSignUp");
            }

            try
            {
                var _ = BusinessID;
                return action();
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] = "Phiên làm việc không hợp lệ. Vui lòng đăng nhập lại.";
                return RedirectToAction("SignIn", "LogInSignUp");
            }
        }

        protected async Task<IActionResult> RequireLoginAsync(Func<Task<IActionResult>> action)
        {
            if (!IsLoggedIn)
            {
                TempData["Error"] = "Vui lòng đăng nhập để tiếp tục.";
                return RedirectToAction("SignIn", "LogInSignUp");
            }

            try
            {
                var _ = BusinessID;
                return await action();
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] = "Phiên làm việc không hợp lệ. Vui lòng đăng nhập lại.";
                return RedirectToAction("SignIn", "LogInSignUp");
            }
        }

        // 🟩 Thêm phân quyền riêng cho Admin
        protected IActionResult RequireAdmin(Func<IActionResult> action)
        {
            return RequireLogin(() =>
            {
                if (UserType != "Admin")
                {
                    TempData["Error"] = "Bạn không có quyền truy cập vào chức năng này.";
                    return RedirectToAction("Index", "Home");
                }
                return action();
            });
        }

        protected async Task<IActionResult> RequireAdminAsync(Func<Task<IActionResult>> action)
        {
            return await RequireLoginAsync(async () =>
            {
                if (UserType != "Admin")
                {
                    TempData["Error"] = "Bạn không có quyền truy cập vào chức năng này.";
                    return RedirectToAction("Index", "Home");
                }
                return await action();
            });
        }

        // 🟦 Thêm phân quyền riêng cho User
        protected IActionResult RequireUser(Func<IActionResult> action)
        {
            return RequireLogin(() =>
            {
                if (UserType != "User")
                {
                    TempData["Error"] = "Chỉ nhân viên mới được truy cập vào chức năng này.";
                    return RedirectToAction("Index", "Home");
                }
                return action();
            });
        }

        protected async Task<IActionResult> RequireUserAsync(Func<Task<IActionResult>> action)
        {
            return await RequireLoginAsync(async () =>
            {
                if (UserType != "User")
                {
                    TempData["Error"] = "Chỉ nhân viên mới được truy cập vào chức năng này.";
                    return RedirectToAction("Index", "Home");
                }
                return await action();
            });
        }
    }
}
