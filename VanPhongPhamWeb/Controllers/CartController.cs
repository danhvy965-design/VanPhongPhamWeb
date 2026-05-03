using Microsoft.AspNetCore.Mvc;
using VanPhongPhamWeb.Models;
using System.Text.Json;

namespace VanPhongPhamWeb.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _db;

        public CartController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        public IActionResult AddToCart(int id)
        {
            var product = _db.Products.Find(id);
            if (product == null) return NotFound();

            var cart = GetCartItems();
            var item = cart.Find(p => p.ProductID == id);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductID = product.ProductID,
                    // Sửa lỗi CS8601: Sử dụng toán tử ?? để đảm bảo không gán null vào string
                    ProductName = product.ProductName ?? "Sản phẩm không tên",
                    Price = product.Price,
                    ImageURL = product.ImageURL ?? string.Empty,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            SaveCartSession(cart);
            return RedirectToAction("Index");
        }

        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCartItems();
            var item = cart.Find(p => p.ProductID == id);

            if (item != null)
            {
                cart.Remove(item);
            }

            SaveCartSession(cart);
            return RedirectToAction("Index");
        }

        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCartItems();
            var item = cart.Find(p => p.ProductID == id);

            if (item != null)
            {
                if (quantity > 0)
                {
                    item.Quantity = quantity;
                }
                else
                {
                    cart.Remove(item);
                }
            }

            SaveCartSession(cart);
            return RedirectToAction("Index");
        }

        public IActionResult Checkout()
        {
            var cart = GetCartItems();
            if (cart.Count == 0)
            {
                return RedirectToAction("Index");
            }
            return View(new Order());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(Order order)
        {
            var cart = GetCartItems();
            if (cart.Count == 0) return RedirectToAction("Index");

            if (ModelState.IsValid)
            {
                order.OrderDate = DateTime.Now;
                order.TotalAmount = cart.Sum(x => x.Total);

                _db.Orders.Add(order);
                _db.SaveChanges();

                foreach (var item in cart)
                {
                    var detail = new OrderDetail
                    {
                        OrderID = order.OrderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        Price = item.Price
                    };
                    _db.OrderDetails.Add(detail);
                }
                _db.SaveChanges();

                HttpContext.Session.Remove("cart");

                return View("OrderSuccess", order);
            }

            return View(order);
        }

        // ============================================================
        // CÁC HÀM PHỤ ĐÃ SỬA LỖI CS8601 & CS8604
        // ============================================================

        private List<CartItem> GetCartItems()
        {
            // Sử dụng dấu ? để truy cập Session an toàn (CS8602)
            var sessionData = HttpContext.Session.GetString("cart");

            if (string.IsNullOrEmpty(sessionData))
            {
                return new List<CartItem>();
            }

            // Sửa lỗi CS8601: Đảm bảo Deserialize không trả về null bằng cách dùng ?? new List
            return JsonSerializer.Deserialize<List<CartItem>>(sessionData) ?? new List<CartItem>();
        }

        private void SaveCartSession(List<CartItem> cart)
        {
            var sessionData = JsonSerializer.Serialize(cart);
            // Đảm bảo sessionData không null trước khi gán vào Session
            HttpContext.Session.SetString("cart", sessionData ?? "[]");
        }
    }
}