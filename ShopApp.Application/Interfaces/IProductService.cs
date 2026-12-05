using ShopApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Application.Interfaces
{
    public interface IProductService
    {
        void CreateProduct(string name, int count, decimal price, int categoryId);
        Product UpdateProduct(int productId, string name,int count, decimal price, int categoryId);
        void DeleteProductById(int productId);
        Product GetProductById(int productId);
        List<Product> SearchProductsByName(string searchTerm);
        List<Product> FilterProductsByCategoryName(string categoryName);
        List<Product> SortProductsByPrice();
        List<Product> GetAllProducts();
    }
}
