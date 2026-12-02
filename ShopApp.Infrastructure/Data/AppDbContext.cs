using ShopApp.Application.Interfaces;
using ShopApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Infrastructure.Data
{
    public class AppDbContext : IAppDbContext
    {
        private int _categoryId=1;
        private int _productId=1;
        public List<Category> Categories { get; }=new();

        public List<Product> Products { get; }=new();



        public int GenerateCategoryId()
        {
            return _categoryId++;
        }

        public int GenerateProductId()
        {
            return _productId++;
        }
    }
}
