using Microsoft.EntityFrameworkCore;

namespace VanPhongPhamWeb.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // BẮT BUỘC PHẢI CÓ DÒNG NÀY: Để sửa 4 lỗi đỏ CS1061 bên AccountController
        public DbSet<User> Users { get; set; }

        public DbSet<Product> Products { get; set; }

        // BẮT BUỘC MỞ LẠI: Phải bỏ dấu // để hết lỗi đỏ CS1061 (cho giỏ hàng/đơn hàng)
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // BẮT BUỘC MỞ LẠI: Cấu hình decimal để tránh lỗi khi lưu dữ liệu
            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.Price)
                .HasColumnType("decimal(18,2)");
        }
    }
}