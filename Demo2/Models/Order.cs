using System.ComponentModel.DataAnnotations.Schema;

namespace Demo2.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int Quantity { get; set; }
        public DateOnly OrderDate {  get; set; }
        public MenuItem MenuItem { get; set; }
        [ForeignKey("MenuItem")]
        public int MenuItemId { get; set; }
    }
}
