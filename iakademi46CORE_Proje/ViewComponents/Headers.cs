using iakademi46CORE_Proje.Models.MVVM;
using Microsoft.AspNetCore.Mvc;

namespace iakademi46CORE_Proje.ViewComponents
{
    public class Headers : ViewComponent
    {
        iakademi46Context context = new iakademi46Context();

        public IViewComponentResult Invoke()
        {
            List<Category> categories = context.Categories.Where(c => c.Active == true).ToList();
            return View(categories);
        }
    }
}
