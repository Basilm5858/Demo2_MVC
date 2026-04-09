using Demo2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo2.Controllers
{
    public class MenuItemController : Controller
    {
        private readonly ICategory category;
        private readonly IMenuItem menuItem;
        public MenuItemController(ICategory category, IMenuItem menuItem)
        {
            this.category = category;
            this.menuItem = menuItem;
        }
        // GET: MenuItemController
        public IActionResult Index()
        {
            var res = menuItem.GetAllMenuItems();
            return View(res);
        }

        // GET: MenuItemController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MenuItemController/Create
        public IActionResult Create()
        {
            var vm = new MenuItemVM
            {
                categories = category.GetAllCategories()
            };

            return View(vm);
        }

        // POST: MenuItemController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MenuItemVM vm)
        {

            var res = new MenuItem
            {
                MenuItemId = vm.Id,
                Name = vm.Name,
                Price = vm.Price,
                CategoryId = vm.CategoryId
            };
            menuItem.AddMenuItem(res);
            return RedirectToAction(nameof(Index));
        }

        // GET: MenuItemController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: MenuItemController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MenuItemController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MenuItemController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
