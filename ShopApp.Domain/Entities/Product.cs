using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Domain.Entities
{
    public sealed class Product:BaseEntity
    {
        public string ProductName { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }
        public Category Category { get; set; }
        public Product(int id, string productName, int count, decimal price, Category category):base(id)
        {
            ProductName = productName;
            Count = count;
            Price = price;
            Category = category;
        }
    }
}
