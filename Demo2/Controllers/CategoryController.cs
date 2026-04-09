using Demo2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo2.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategory repo;
        public CategoryController(ICategory repo)
        {
            this.repo = repo;
        }

        // GET: CategoryController
        public IActionResult Index()
        {
            var res = repo.GetAllCategories();
            return View(res);
        }

        // GET: CategoryController/Details/5
        public IActionResult Details(int id)
        {
            var res = repo.GetCategoryById(id);
            return View(res);
        }

        // GET: CategoryController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category collection)
        {
            repo.AddCategory(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: CategoryController/Edit/5
        public IActionResult Edit(int id)
        {
            var res = repo.GetCategoryById(id);
            return View(res);
        }

        // POST: CategoryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Category collection)
        {
            repo.UpdateCategory(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: CategoryController/Delete/5
        public IActionResult Delete(int id)
        {
            var res = repo.GetCategoryById(id);
            return View(res);
        }

        // POST: CategoryController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Category collection)
        {
            repo.DeleteCategory(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
