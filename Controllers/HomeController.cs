using Microsoft.AspNetCore.Mvc;
using VanPhongPhamWeb.Models;
using System.Linq;

namespace VanPhongPhamWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        // Constructor: Kết nối Database thông qua AppDbContext
        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        // ============================================================
        // 1. TRANG CHỦ: Hiển thị danh sách sản phẩm + TÌM KIẾM
        // ============================================================
        public IActionResult Index(string searchString)
        {
            // Lấy toàn bộ danh sách sản phẩm dưới dạng truy vấn (Queryable)
            var products = from p in _db.Products select p;

            // Nếu người dùng có nhập từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(searchString))
            {
                // Lọc danh sách: Tên sản phẩm phải chứa từ khóa (không phân biệt hoa thường)
                products = products.Where(s => s.ProductName.Contains(searchString));

                // Lưu lại từ khóa để hiển thị lại trên ô tìm kiếm nếu cần
                ViewData["CurrentFilter"] = searchString;
            }

            // Gửi danh sách đã lọc (hoặc tất cả) ra ngoài giao diện Index.cshtml
            return View(products.ToList());
        }

        // ============================================================
        // 2. TRANG CHI TIẾT: Hiển thị 1 sản phẩm cụ thể
        // ============================================================
        public IActionResult Details(int id)
        {
            // LƯU Ý: Nếu trong file Product.cs của bạn, khóa chính tên là "Id" (chữ I viết hoa) 
            // thì bạn sửa chữ "ProductID" ở dưới thành "Id" nhé. 
            // Nếu file Product.cs bạn đặt là "ProductID" thì cứ giữ nguyên.
            var product = _db.Products.FirstOrDefault(p => p.ProductID == id);

            // Nếu không tìm thấy thì báo lỗi 404
            if (product == null)
            {
                return NotFound();
            }

            // Nếu thấy thì gửi dữ liệu sản phẩm sang trang Details.cshtml
            return View(product);
        }
    }
}