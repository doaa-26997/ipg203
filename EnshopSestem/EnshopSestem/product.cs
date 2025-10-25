using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EnshopSystem
{
    // هذا هو الصنف الأساسي لكل المنتجات
    public abstract class Product
    {
        public int Id { get; }
        public string Name { get; }
        public string Brand { get; }
        public decimal Price { get; }

        // منشئ الصنف الأساسي
        public Product(int id, string name, string brand, decimal price)
        {
            Id = id;
            Name = name;
            Brand = brand;
            Price = price;
        }

        // كل صنف فرعي لازم يعرف كيف يعرض معلوماته
        public abstract void DisplayInfo();
    }

    // صنف للإلكترونيات
    public class Electronics : Product
    {
        public string Specs { get; }

        public Electronics(int id, string name, string brand, decimal price, string specs)
            : base(id, name, brand, price)
        {
            Specs = specs;
        }

        public override void DisplayInfo()
        {
            // هنا نعرض معلومات الإلكترونيات بطريقة بسيطة
            Console.WriteLine($"إلكترونيات: {Name} - {Brand} - السعر: {Price} - {Specs}");
        }
    }

    // صنف للملابس
    public class Clothes : Product
    {
        public string Size { get; }
        public string Material { get; }

        public Clothes(int id, string name, string brand, decimal price, string size, string material)
            : base(id, name, brand, price)
        {
            Size = size;
            Material = material;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"ملابس: {Name} ({Brand}) - المقاس: {Size} - الخامة: {Material} - السعر: {Price}");
        }
    }

    // صنف للأغذية
    public class Food : Product
    {
        public DateTime ExpiryDate { get; }

        public Food(int id, string name, string brand, decimal price, DateTime expiryDate)
            : base(id, name, brand, price)
        {
            ExpiryDate = expiryDate;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"غذاء: {Name} - {Brand} - السعر: {Price} - تاريخ الانتهاء: {ExpiryDate:yyyy/MM/dd}");
        }
    }

    // مولد أرقام المنتجات
    public static class IdGenerator
    {
        private static int nextId = 1;
        public static int NextId() => nextId++;
    }
}


