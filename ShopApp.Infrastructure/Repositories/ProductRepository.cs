using ShopApp.Application.Interfaces;
using ShopApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Infrastructure.Repositories
{
    public class ProductRepository:IProductRepository
    {
        private readonly IAppDbContext _context;
        public ProductRepository(IAppDbContext context)
        {
            _context = context;
        }

        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
        }

        public void DeleteProduct(Product product)
        {
            _context.Products.Remove(product);
        }

        public void DeleteProductsByCategoryId(int categoryId)
        {
            _context.Products.RemoveAll(p => p.Category.Id == categoryId);
        }

        public int GenerateProductId()
        {
            return _context.GenerateProductId();
        }

        public List<Product> GetAllProducts()
        {
            return _context.Products.ToList();
        }

        public Product? GetProductById(int productId)
        {
            return _context.Products.FirstOrDefault(p=>p.Id == productId);
        }

        public void UpdateProduct(Product product)
        {
            int index= _context.Products.FindIndex(p=>p.Id==product.Id);
            if (index != -1)
            {
                _context.Products[index] = product;
            }
        }
    }
}
