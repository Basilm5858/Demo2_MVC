namespace Demo2.Models
{
    public interface IMenuItem
    {
        List<MenuItem> GetAllMenuItems();
        MenuItem GetMenuItemById(int id);
        void AddMenuItem(MenuItem item);
        void UpdateMenuItem(MenuItemVM vm);
        void DeleteMenuItem(int id);
    }
}
