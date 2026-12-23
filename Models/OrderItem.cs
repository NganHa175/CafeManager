namespace CafeManagement.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; } = "";
        public long Price { get; set; }
        public int Quantity { get; set; }
        public string Note { get; set; } = "";
        public long Subtotal => Price * Quantity;
    }
}
