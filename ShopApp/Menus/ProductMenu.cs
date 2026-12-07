using ShopApp.Controller;
using ShopApp.Domain.Entities;
using ShopApp.Enums;
using ShopApp.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Menus
{
    public class ProductMenu
    {
        private readonly ProductController _productController;
        public ProductMenu(ProductController productController)
        {
             _productController = productController;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("===== PRODUCT MENU =====");
                Console.WriteLine("1. Create Product");
                Console.WriteLine("2. Update Product");
                Console.WriteLine("3. Delete Product");
                Console.WriteLine("4. Get Product By ID");
                Console.WriteLine("5. Search Products By Name");
                Console.WriteLine("6. Sort Products By Price");
                Console.WriteLine("7. Filter Products By Category Name");
                Console.WriteLine("8. Get All Products");
                Console.WriteLine("0. Back");

                int choice = InputHelper.ReadInt("Choose an option: ");

                try
                {
                    switch ((ProductMenuOptions)choice)
                    {
                        case ProductMenuOptions.CreateProduct:
                            CreateProduct();
                            break;

                        case ProductMenuOptions.UpdateProduct:
                            UpdateProduct();
                            break;

                        case ProductMenuOptions.DeleteProduct:
                            DeleteProduct();
                            break;

                        case ProductMenuOptions.GetProductById:
                            GetProductById();
                            break;

                        case ProductMenuOptions.SearchProductsByName:
                            SearchProductsByName();
                            break;

                        case ProductMenuOptions.SortProductsByPrice:
                            SortProductsByPrice();
                            break;

                        case ProductMenuOptions.FilterProductsByCategoryName:
                            FilterProductsByCategoryName();
                            break;

                        case ProductMenuOptions.GetAllProducts:
                            GetAllProducts();
                            break;

                        case ProductMenuOptions.Back:
                            return;

                        default:
                            Console.WriteLine("Invalid menu option!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error:{ex.Message}");
                }



            }
        }


        private void CreateProduct()
        {
            string name = InputHelper.ReadString("Enter product name: ");
            int count = InputHelper.ReadInt("Enter product count: ");
            decimal price = InputHelper.ReadDecimal("Enter product price: ");
            int categoryId = InputHelper.ReadInt("Enter category ID: ");
            
            _productController.CreateProduct(name, count, price, categoryId);

            Console.WriteLine("Product created successfully!");

        }

        private void UpdateProduct()
        {
            int productId = InputHelper.ReadInt("Enter product ID: ");
            string name = InputHelper.ReadString("Enter new product name: ");
            int count = InputHelper.ReadInt("Enter new product count: ");
            decimal price = InputHelper.ReadDecimal("Enter new product price: ");
            int categoryId = InputHelper.ReadInt("Enter new category ID: ");

            _productController.UpdateProduct(productId, name, count, price, categoryId);

            Console.WriteLine("Product updated successfully!");
        }

        public void DeleteProduct()
        {
            int productId = InputHelper.ReadInt("Enter product ID: ");

            _productController.DeleteProductById(productId);

            Console.WriteLine("Product deleted successfully!");
        }

        private void GetProductById()
        {
            int productId = InputHelper.ReadInt("Enter product ID: ");

            var product = _productController.GetProductById(productId);

            Console.WriteLine("===== PRODUCT DETAILS =====");
            Console.WriteLine($"ID: {product.Id}");
            Console.WriteLine($"Name: {product.ProductName}");
            Console.WriteLine($"Count: {product.Count}");
            Console.WriteLine($"Price: {product.Price}");
            Console.WriteLine($"Category: {product.Category.CategoryName}");
            Console.WriteLine($"Created At: {product.CreatedAt}");
        }

        private void SearchProductsByName()
        {
            string searchTerm = InputHelper.ReadString("Enter product name to search: ");

            var products = _productController.SearchProductsByName(searchTerm);

            if (products.Count == 0)
            {
                Console.WriteLine("No matching products found!");
                return;
            }

            Console.WriteLine("===== SEARCH RESULTS =====");

            foreach (var product in products)
            {
                Console.WriteLine($"ID: {product.Id} |" +
                    $" Name: {product.ProductName} | Count: {product.Count} | " +
                    $"Price: {product.Price} | Category: {product.Category.CategoryName}");
            }
        }


        private void SortProductsByPrice()
        {
            var products = _productController.SortProductsByPrice();

            if (products.Count == 0)
            {
                Console.WriteLine("No products found!");
                return;
            }

            Console.WriteLine("===== SORTED PRODUCTS =====");

            foreach (var product in products)
            {
                Console.WriteLine($"ID: {product.Id} | Name: {product.ProductName} |" +
                    $" Count: {product.Count} | Price: {product.Price} | Category: {product.Category.CategoryName}");
            }
        }


        private void FilterProductsByCategoryName()
        {
            string categoryName = InputHelper.ReadString("Enter category name: ");

            var products = _productController.FilterProductsByCategoryName(categoryName);

            if (products.Count == 0)
            {
                Console.WriteLine("No products found in this category!");
                return;
            }

            Console.WriteLine("===== FILTERED PRODUCTS =====");

            foreach (var product in products)
            {
                Console.WriteLine($"ID: {product.Id} | Name: {product.ProductName} | " +
                    $"Count: {product.Count} | Price: {product.Price} | Category: {product.Category.CategoryName}");
            }
        }

        private void GetAllProducts()
        {
            var products = _productController.GetAllProducts();

            if (products.Count == 0)
            {
                Console.WriteLine("No products found!");
                return;
            }

            Console.WriteLine("===== ALL PRODUCTS =====");

            foreach (var product in products)
            {
                Console.WriteLine($"ID: {product.Id} | Name: {product.ProductName} |" +
                    $" Count: {product.Count} | Price: {product.Price} | Category: {product.Category.CategoryName}");
            }
        }


    }
}
