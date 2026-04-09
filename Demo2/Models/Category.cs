using System.ComponentModel.DataAnnotations;

namespace Demo2.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        public string CategoryName { get; set; }
        public List<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
    }
}
