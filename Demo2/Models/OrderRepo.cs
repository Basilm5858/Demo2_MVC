using Microsoft.EntityFrameworkCore;

namespace Demo2.Models
{
    public class OrderRepo : IOrder
    {
        private readonly My_AppContext c;
        public OrderRepo(My_AppContext c)
        {
            this.c = c;
        }
        public List<Order> GetAllOrders()
        {
            return c.orders
                .Include(x => x.MenuItem)
                .ToList();
        }
        public Order GetOrdersById(int id)
        {
            return c.orders
                .Include(x => x.MenuItem)
                .FirstOrDefault(x => x.MenuItemId == id);
        }
        public void AddOrder(Order item)
        {
            c.orders.Add(item);
            c.SaveChanges();
        }
        public void UpdateOrder(OrderVM vm)
        {
            var exis = c.orders.Find(vm.Id);
            if (exis != null)
            {
                exis.OrderId = vm.Id;
                exis.OrderDate = vm.OrderDate;
                exis.Quantity = vm.Quantity;
            }
            c.SaveChanges();
        }
        public void DeleteOrder(int id)
        {
            var res = c.orders.Find(id);
            if (res != null)
            {
                c.orders.Remove(res);
            }
        }
    }
}
