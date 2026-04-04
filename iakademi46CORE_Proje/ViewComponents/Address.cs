using iakademi46CORE_Proje.Models.MVVM;
using Microsoft.AspNetCore.Mvc;

namespace iakademi46CORE_Proje.ViewComponents
{
    public class Address : ViewComponent
    {
        iakademi46Context context = new iakademi46Context();

        public string Invoke()
        {
            string? address = context.Settings.FirstOrDefault(s => s.SettingID == 1)?.Address;
            return $"{address}";
        }
    }
}
