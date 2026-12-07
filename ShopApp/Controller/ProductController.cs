using ShopApp.Application.Interfaces;
using ShopApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Controller
{
    public class ProductController
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public void CreateProduct(string name, int count, decimal price, int categoryId)
        {
            _productService.CreateProduct(name, count, price, categoryId);
        }

        public Product UpdateProduct(int productId, string name, int count, decimal price, int categoryId)
        {
            return _productService.UpdateProduct(productId, name, count, price, categoryId);
        }

        public void DeleteProductById(int productId)
        {
            _productService.DeleteProductById(productId);
        }

        public Product GetProductById(int productId)
        {
            return _productService.GetProductById(productId);
        }

        public List<Product> SearchProductsByName(string searchTerm)
        {
            return _productService.SearchProductsByName(searchTerm);
        }

        public List<Product> SortProductsByPrice()
        {
            return _productService.SortProductsByPrice();
        }

        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            return _productService.FilterProductsByCategoryName(categoryName);
        }
        public List<Product> GetAllProducts()
        {
            return _productService.GetAllProducts();
        }

    }
}
