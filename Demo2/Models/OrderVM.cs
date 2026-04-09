namespace Demo2.Models
{
    public class OrderVM
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public DateOnly OrderDate { get; set; }
        public int MenuItemId { get; set; }
        public List<MenuItem> menuItems = new List<MenuItem>();
    }
}
