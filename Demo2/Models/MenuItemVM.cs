using System.ComponentModel.DataAnnotations.Schema;

namespace Demo2.Models
{
    public class MenuItemVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public List<Category> categories { get; set; } = new List<Category>();
        public int CategoryId { get; set; }
    }
}
