using System;
using System.Collections.Generic;

using System;
using System.Collections.Generic;

namespace EnshopSystem
{
    // إحصائيات عامة للمتجر
    public static class StoreStats
    {
        public static int TotalProducts { get; private set; } = 0;
        public static decimal TotalSales { get; private set; } = 0;

        public static void IncreaseProducts() => TotalProducts++;
        public static void AddSale(decimal amount) => TotalSales += amount;
    }

    // صنف المتجر
    public class Shop
    {
        // أحداث بسيطة عند إضافة أو بيع منتج
        public event Action<Product>? OnProductAdd;
        public event Action<Product>? OnProductSell;

        // تخزين المنتجات داخل المتجر
        private List<Product> myProducts = new List<Product>();

        // إضافة منتج جديد
        public void AddProduct(Product p)
        {
            myProducts.Add(p);
            StoreStats.IncreaseProducts();
            OnProductAdd?.Invoke(p);
        }

        // بيع منتج حسب رقم المنتج
        public bool SellProduct(int id)
        {
            var product = myProducts.Find(p => p.Id == id);
            if (product == null) return false;

            // خطوة إضافية بسيطة قبل البيع
            decimal priceBeforeSale = product.Price;

            myProducts.Remove(product);
            StoreStats.AddSale(priceBeforeSale);
            OnProductSell?.Invoke(product);

            return true;
        }

        // عرض كل المنتجات
        public void ShowProducts()
        {
            if (myProducts.Count == 0)
            {
                Console.WriteLine("لا يوجد منتجات حاليا.");
                return;
            }

            foreach (var p in myProducts)
                p.DisplayInfo();
        }

        // دالة مساعدة لحساب عدد المنتجات
        public int CountProducts() => myProducts.Count;
    }
}