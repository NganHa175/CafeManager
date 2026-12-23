namespace CafeManagement.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public long Price { get; set; }
        public string Category { get; set; } = "";
        public bool IsAvailable { get; set; } = true;
        public string ImagePath { get; set; } = "";
    }
}
