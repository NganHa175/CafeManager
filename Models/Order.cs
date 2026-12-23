namespace CafeManagement.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public string TableName { get; set; } = "";
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? PaidAt { get; set; }
        public string Status { get; set; } = "Open"; // "Open", "Paid", "Cancelled"
        public long TotalAmount { get; set; }
        public int DiscountPercent { get; set; }
        public long DiscountAmount { get; set; }
        public long? CashGiven { get; set; }
        public string PaymentMethod { get; set; } = "Cash"; // "Cash", "Transfer"
    }
}
