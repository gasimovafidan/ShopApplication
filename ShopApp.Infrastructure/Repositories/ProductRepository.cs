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
            throw new NotImplementedException();
        }

        public void DeleteProduct(Product product)
        {
            throw new NotImplementedException();
        }

        public void DeleteProductsByCategoryId(int categoryId)
        {
            _context.Products.RemoveAll(p => p.Category.Id == categoryId);
        }

        public int GenerateProductId()
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAllProducts()
        {
            throw new NotImplementedException();
        }

        public Product? GetProductById(int productId)
        {
            throw new NotImplementedException();
        }

        public void UpdateProduct(Product product)
        {
            throw new NotImplementedException();
        }
    }
}
