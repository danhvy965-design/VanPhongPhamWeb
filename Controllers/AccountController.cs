using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using VanPhongPhamWeb.Models;
using System.Linq;

namespace VanPhongPhamWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        // Gọi AppDbContext để kết nối Database
        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. ĐĂNG KÝ
        // ==========================================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user, string ConfirmPassword)
        {
            if (user.Password != ConfirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View();
            }

            // Kiểm tra trùng lặp Email hoặc Tên đăng nhập
            if (_context.Users.Any(u => u.Email == user.Email || u.Username == user.Username))
            {
                ViewBag.Error = "Email hoặc Tên đăng nhập đã tồn tại!";
                return View();
            }

            // Lưu vào Database thật
            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        // ==========================================
        // 2. ĐĂNG NHẬP
        // ==========================================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string Username, string Password)
        {
            // Tìm trong Database khớp cả Username/Email và Mật khẩu
            var user = _context.Users.FirstOrDefault(u =>
                (u.Username == Username || u.Email == Username) && u.Password == Password);

            if (user != null)
            {
                // Đăng nhập thành công -> Lưu Session
                HttpContext.Session.SetString("User", user.Username);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }

        // ==========================================
        // 3. QUÊN MẬT KHẨU
        // ==========================================
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(string Email)
        {
            // Tìm Email trong Database
            var user = _context.Users.FirstOrDefault(u => u.Email == Email);

            if (user != null)
            {
                TempData["SuccessMessage"] = "Mật khẩu của bạn là: " + user.Password;
                return RedirectToAction("Login");
            }

            ViewBag.Error = "Email này không tồn tại trong hệ thống!";
            return View();
        }

        // ==========================================
        // 4. ĐĂNG XUẤT
        // ==========================================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}