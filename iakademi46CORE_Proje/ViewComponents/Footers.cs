using iakademi46CORE_Proje.Models.MVVM;
using Microsoft.AspNetCore.Mvc;

namespace iakademi46CORE_Proje.ViewComponents
{
    public class Footers : ViewComponent
    {
        iakademi46Context context = new iakademi46Context();

        public IViewComponentResult Invoke()
        {
            List<Supplier> suppliers = context.Suppliers.Where(c => c.Active == true).ToList();
            return View(suppliers);
        }
    }
}
