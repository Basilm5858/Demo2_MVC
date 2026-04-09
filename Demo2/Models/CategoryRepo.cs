namespace Demo2.Models
{
    public class CategoryRepo : ICategory
    {
        private readonly My_AppContext c;
        public CategoryRepo(My_AppContext c)
        {
            this.c = c;
        }

        public List<Category> GetAllCategories()
        {
            return c.categories.ToList();
        }
        public Category GetCategoryById(int id)
        {
            return c.categories.Find(id);
        }
        public void AddCategory(Category category)
        {
            c.categories.Add(category);
            c.SaveChanges();
        }
        public void UpdateCategory(Category category)
        {
            c.categories.Update(category);
            c.SaveChanges();
        }
        public void DeleteCategory(int id)
        {
            var res = c.categories.Find(id);
            c.categories.Remove(res);
            c.SaveChanges();
        }
    }
}
