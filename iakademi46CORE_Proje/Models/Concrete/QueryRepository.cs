using iakademi46CORE_Proje.Models.MVVM;

namespace iakademi46CORE_Proje.Models.Concrete
{
    public class QueryRepository
    {
        iakademi46Context context = new iakademi46Context();

        public void Queries()
        {
            // sadece bir kayıt, bütün kolonlarının bilgisi
            Product? product = context.Products?.FirstOrDefault(p => p.ProductID == 4);

            // select * from Products
            List<Product>? products = context.Products?.ToList();

            string? productName = context.Products?.FirstOrDefault(p => p.ProductID == 4).ProductName;
            decimal? unitprice = context.Products?.FirstOrDefault(p => p.ProductID == 4).UnitPrice;
        }

    }
}
