using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnshopSystem
{
    // صنف الزبون
    public class Customer
    {
        public int Id { get; }
        public string Name { get; }
        public string Email { get; }

        public Customer(int id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }

        // عرض معلومات الزبون
        public void DisplayInfo()
        {
            Console.WriteLine($"الزبون: {Name} - البريد: {Email}");
        }
    }
}