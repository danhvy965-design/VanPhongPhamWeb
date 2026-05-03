using System.ComponentModel.DataAnnotations;

namespace VanPhongPhamWeb.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        public int? CategoryID { get; set; }

        // Sửa lỗi CS8618: Gán giá trị mặc định là chuỗi rỗng
        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        // Các thuộc tính có dấu ? đã được phép null nên không cần gán giá trị mặc định
        public string? ImageURL { get; set; }

        public string? Description { get; set; }
    }
}