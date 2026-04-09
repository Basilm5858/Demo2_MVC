using System.ComponentModel.DataAnnotations.Schema;

namespace Demo2.Models
{
    public class MenuItem
    {
        public int MenuItemId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Category Category { get; set; }
        [ForeignKey("Category")]
        public int 	CategoryId { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
