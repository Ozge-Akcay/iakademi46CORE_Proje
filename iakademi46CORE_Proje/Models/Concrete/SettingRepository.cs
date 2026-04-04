using iakademi46CORE_Proje.Models.MVVM;

namespace iakademi46CORE_Proje.Models.Concrete
{
    public class SettingRepository
    {
        iakademi46Context context = new iakademi46Context();
        // Get
        public Setting? Get()
        {
            return context.Settings?.FirstOrDefault();
        }
        // Update
        public bool Update(Setting setting)
        {
            try
            {
                context.Settings?.Update(setting);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
