using ShopApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Application.Interfaces
{
    public interface IProductRepository
    {
        int GenerateProductId();

        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(Product product);

        Product? GetProductById(int productId);
        List<Product> GetAllProducts();
        void DeleteProductsByCategoryId(int categoryId);

        bool ProductExistsByName(string productName);

        bool ProductExistsByName(string productName, int productId);

    }
}
