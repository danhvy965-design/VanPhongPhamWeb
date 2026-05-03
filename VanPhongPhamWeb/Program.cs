using Microsoft.EntityFrameworkCore;
using VanPhongPhamWeb.Models;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// 1. CẤU HÌNH SERVICES
// ============================================================

// Đăng ký kết nối SQL Server (Sử dụng chuỗi kết nối từ appsettings.json)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

// Cấu hình Session cho Giỏ hàng và Đăng nhập
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Đăng ký HttpContextAccessor (Cần thiết cho việc lấy Session ở View/Middleware)
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ============================================================
// 2. CẤU HÌNH MIDDLEWARE
// ============================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Kích hoạt Session (Phải đặt trước UseAuthorization)
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ============================================================
// 3. TỰ ĐỘNG TẠO DATABASE VÀ BẢNG
// ============================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        // Lệnh này sẽ tự động kiểm tra và tạo Database "VanPhongPhamDB" cùng bảng "Users" nếu chưa tồn tại
        context.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi khi khởi tạo Database.");
    }
}

app.Run();