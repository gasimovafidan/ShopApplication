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
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }

            if (product.Category == null)
            {
                throw new ArgumentException("Product category cannot be null!");
            }

            if (product.Id <= 0)
            {
                throw new ArgumentException("Product ID must be greater than zero!");
            }

            if (_context.Products.Any(p => p.Id == product.Id))
            {
                throw new InvalidOperationException("Product with this ID already exists!");
            }

            _context.Products.Add(product);
        }

        public void DeleteProduct(Product product)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }

            var existingProduct = _context.Products
                .FirstOrDefault(p => p.Id == product.Id);

            if (existingProduct == null)
            {
                throw new InvalidOperationException("Product not found!");
            }

            _context.Products.Remove(existingProduct);
        }


        public void DeleteProductsByCategoryId(int categoryId)
        {
            if (categoryId <= 0)
            {
                throw new ArgumentException("Category ID must be greater than zero!");
            }

            _context.Products.RemoveAll(p =>
                p.Category != null && p.Category.Id == categoryId);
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
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }

            if (product.Category == null)
            {
                throw new ArgumentException("Product category cannot be null!");
            }

            if (product.Id <= 0)
            {
                throw new ArgumentException("Product ID must be greater than zero!");
            }

            int index = _context.Products.FindIndex(p => p.Id == product.Id);

            if (index == -1)
            {
                throw new InvalidOperationException("Product not found!");
            }

            _context.Products[index] = product;
        }

        public bool ProductExistsByName(string productName)
        {
            return _context.Products.Any(p => string.Equals(p.ProductName, productName, StringComparison.OrdinalIgnoreCase));
        }


        public bool ProductExistsByName(string productName, int productId)
        {
            return _context.Products.Any(p => p.Id != productId && string.Equals( p.ProductName, productName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
