using Microsoft.AspNetCore.Mvc;
using QuanLiCafeSaaS.Models;
using QuanLiCafeSaaS.Repositories;
using QuanLiCafeSaaS.Data;

namespace QuanLiCafeSaaS.Controllers
{
    public class LogInSignUpController : Controller
    {
        private readonly IAdminRepository _adminRepo;
        private readonly IUserRepository _userRepo;
        private readonly ApplicationDbContext _context;

        public LogInSignUpController(IAdminRepository adminRepo, IUserRepository userRepo, ApplicationDbContext context)
        {
            _adminRepo = adminRepo;
            _userRepo = userRepo;
            _context = context;
        }
        // GET: /LogInSignUp/SignUp
        public IActionResult SignUp()
        {
            return View();
        }

        // GET: /LogInSignUp/SignIn
        public IActionResult SignIn()
        {
            return View();
        }

        // POST: /LogInSignUp/SignUp
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(Admin admin, string BusinessName)
        {
            if (!ModelState.IsValid)
                return View(admin);

            if (string.IsNullOrWhiteSpace(BusinessName))
            {
                TempData["Error"] = "Vui lòng nhập tên doanh nghiệp hoặc thương hiệu!";
                return View(admin);
            }

            // Kiểm tra trùng tên đăng nhập
            var exists = await _adminRepo.GetByUsernameAsync(admin.Adminname);
            if (exists != null)
            {
                TempData["Error"] = "Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác!";
                return View(admin);
            }

            // Tạo mới Business
            var business = new Business { BusinessName = BusinessName };
            _context.Businesses.Add(business);
            await _context.SaveChangesAsync(); // lưu để lấy ID

            // Gắn BusinessID cho admin
            admin.BusinessID = business.BusinessID;

            await _adminRepo.AddAsync(admin);

            TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction(nameof(SignIn));
        }

        // POST: /LogInSignUp/SignIn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(string Adminname, string PasswordHash)
        {
            if (!ModelState.IsValid)
                return View();

            // === Thử đăng nhập với ADMIN ===
            var admin = await _adminRepo.GetByUsernameAsync(Adminname);
            if (admin != null && await _adminRepo.VerifyPasswordAsync(admin, PasswordHash))
            {
                HttpContext.Session.SetInt32("AdminID", admin.AdminID);
                HttpContext.Session.SetString("AdminName", admin.Adminname);
                HttpContext.Session.SetString("FullName", admin.FullName);
                HttpContext.Session.SetInt32("BusinessID", admin.BusinessID);
                HttpContext.Session.SetString("UserType", "Admin");

                TempData["Success"] = $"Xin chào quản trị viên {admin.FullName}!";
                return RedirectToAction("Index", "Dashboard");
            }

            // === Nếu không phải admin, thử đăng nhập với USER ===
            var user = await _userRepo.GetByUsernameAsync(Adminname);
            if (user != null && await _userRepo.VerifyPasswordAsync(user, PasswordHash))
            {
                HttpContext.Session.SetInt32("UserID", user.UserID);
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("FullName", user.FullName);
                HttpContext.Session.SetInt32("BusinessID", user.Admin.BusinessID);
                HttpContext.Session.SetString("UserType", "User");

                TempData["Success"] = $"Xin chào nhân viên {user.FullName}!";
                return RedirectToAction("ProductGrid", "Order");
            }

            // == Nếu không hợp lệ ===
            ViewBag.Mess = "Sai tên đăng nhập hoặc mật khẩu!";
            ViewBag.Adminname = Adminname;
            ViewBag.PasswordHash = PasswordHash;
            return View();
        }

        // GET: /LogInSignUp/Logout
        [HttpGet]
        public IActionResult Logout()
        {
            // Xóa toàn bộ session
            HttpContext.Session.Clear();

            // Chuyển về trang đăng nhập
            return RedirectToAction("Index", "Home");
        }
    }
}
