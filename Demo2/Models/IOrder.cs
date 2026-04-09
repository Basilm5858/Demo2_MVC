namespace Demo2.Models
{
    public interface IOrder
    {
        List<Order> GetAllOrders();
        Order GetOrdersById(int id);
        void AddOrder(Order item);
        void UpdateOrder(OrderVM vm);
        void DeleteOrder(int id);
    }
}
