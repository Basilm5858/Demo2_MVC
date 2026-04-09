using Demo2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo2.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrder order;
        private readonly IMenuItem menuItemrepo;
        public OrderController(IOrder order, IMenuItem menuItemrepo)
        {
            this.order = order;
            this.menuItemrepo = menuItemrepo;
        }
        // GET: OrderController
        public IActionResult Index()
        {
            var res = order.GetAllOrders();
            return View(res);
        }

        // GET: OrderController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: OrderController/Create
        public IActionResult Create()
        {
            var vm = new OrderVM()
            {
                menuItems = menuItemrepo.GetAllMenuItems()
            };
            return View(vm);
        }

        // POST: OrderController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(OrderVM collection)
        {
            var res = new Order()
            {
                OrderId = collection.Id,
                MenuItemId = collection.MenuItemId,
                OrderDate = collection.OrderDate,
                Quantity = collection.Quantity
            };
            order.AddOrder(res);
            return RedirectToAction(nameof(Index));
        }

        // GET: OrderController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: OrderController/Edit/5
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

        // GET: OrderController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: OrderController/Delete/5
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
