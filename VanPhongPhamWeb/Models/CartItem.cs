namespace VanPhongPhamWeb.Models
{
    public class CartItem
    {
        public int ProductID { get; set; }

        // Sửa lỗi CS8618: Gán giá trị mặc định là chuỗi rỗng
        public string ProductName { get; set; } = string.Empty;

        public string ImageURL { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public decimal Total => Price * Quantity;
    }
}