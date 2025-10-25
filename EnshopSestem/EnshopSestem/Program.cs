using System;

namespace EnshopSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Shop shop = new Shop();

            // ربط الأحداث برسائل بسيطة
            shop.OnProductAdd += p => Console.WriteLine($"تمت إضافة المنتج: {p.Name}");
            shop.OnProductSell += p => Console.WriteLine($"تم بيع المنتج: {p.Name} بسعر {p.Price}");

            // إنشاء منتجات بشكل طبيعي
            var e1 = new Electronics(IdGenerator.NextId(), "حاسوب محمول", "Dell", 450m, "RAM 8GB - SSD 128GB");
            var c1 = new Clothes(IdGenerator.NextId(), "قميص", "ماجيلا", 35m, "M", "قطن");
            var f1 = new Food(IdGenerator.NextId(), "عسل طبيعي", "مناحل الجبل", 12.5m, DateTime.Now.AddMonths(6));

            // إضافة المنتجات
            shop.AddProduct(e1);
            shop.AddProduct(c1);
            shop.AddProduct(f1);

            Console.WriteLine("\n--- المنتجات المتاحة ---");
            shop.ShowProducts();

            Console.WriteLine("\n--- تجربة بيع المنتج رقم 2 ---");
            if (shop.SellProduct(2))
                Console.WriteLine("تم البيع بنجاح.");
            else
                Console.WriteLine("المنتج غير موجود.");

            Console.WriteLine("\n--- المنتجات بعد البيع ---");
            shop.ShowProducts();

            // إحصائيات
            Console.WriteLine($"\nعدد المنتجات الكلي: {StoreStats.TotalProducts}");
            Console.WriteLine($"إجمالي المبيعات: {StoreStats.TotalSales}");

            Console.WriteLine("\nاضغط Enter للخروج...");
            Console.ReadLine();
        }
    }
}
