using Microsoft.EntityFrameworkCore;

namespace Demo2.Models
{
    public class MenuItemRepo : IMenuItem
    {
        private readonly My_AppContext c;
        public MenuItemRepo(My_AppContext c)
        {
            this.c = c;
        }
        public List<MenuItem> GetAllMenuItems()
        {
            return c.menuItems
                .Include(x => x.Category)
                .ToList();
        }
        public MenuItem GetMenuItemById(int id)
        {
            return c.menuItems
                .Include(x => x.Category)
                .FirstOrDefault(x => x.MenuItemId == id);
        }
        public void AddMenuItem(MenuItem item)
        {
            c.menuItems.Add(item);
            c.SaveChanges();
        }
        public void UpdateMenuItem(MenuItemVM vm)
        {
            var exis = c.menuItems.Find(vm.Id);
            if(exis != null)
            {
                exis.MenuItemId = vm.Id;
                exis.Price = vm.Price;
                exis.CategoryId = vm.CategoryId;
            }
            c.SaveChanges();
        }
        public void DeleteMenuItem(int id)
        {
            var res = c.menuItems.Find(id);
            if(res != null)
            {
                c.menuItems.Remove(res);
            }
        }
    }
}
