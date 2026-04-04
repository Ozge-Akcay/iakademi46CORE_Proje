using iakademi46CORE_Proje.Models.MVVM;
using Microsoft.AspNetCore.Mvc;

namespace iakademi46CORE_Proje.ViewComponents
{
    public class Contact : ViewComponent
    {
        iakademi46Context context = new iakademi46Context();

        public IViewComponentResult Invoke()
        {
            Setting setting = context.Settings.FirstOrDefault(s => s.SettingID == 1);
            return View(setting);
        }
    }
}
