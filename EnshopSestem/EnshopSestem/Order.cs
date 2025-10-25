using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System;
using System.Collections.Generic;

namespace EnshopSystem
{
    // صنف الطلبات
    public class Order
    {
        public int Id { get; }
        public Customer Customer { get; }
        public List<Product> Products { get; } = new List<Product>();
        public decimal TotalPrice { get; private set; } = 0;

        public Order(int id, Customer customer)
        {
            Id = id;
            Customer = customer;
        }

        // إضافة منتج للطلب
        public void AddProduct(Product product)
        {
            Products.Add(product);
            TotalPrice += product.Price;
        }

        // عرض الطلب بالكامل
        public void DisplayOrder()
        {
            Console.WriteLine($"\nطلب رقم {Id} للزبون {Customer.Name}:");
            foreach (var p in Products)
            {
                p.DisplayInfo();
            }
            Console.WriteLine($"المجموع: {TotalPrice}\n");
        }
    }
}
