using ShopApp.Controller;
using ShopApp.Domain.Entities;
using ShopApp.Enums;
using ShopApp.Application.Exceptions;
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
        private readonly CategoryController _categoryController;
        public ProductMenu(ProductController productController, CategoryController categoryController)
        {
             _productController = productController;
            _categoryController= categoryController;
        }

        public void Show()
        {
            while (true)
            {
                ConsoleHelper.WritePink("╔══════════════════════════════╗");
                ConsoleHelper.WritePink("        PRODUCT MENU");
                ConsoleHelper.WritePink("╚══════════════════════════════╝");
                ConsoleHelper.WriteTurquoise("1. Create Product");
                ConsoleHelper.WriteTurquoise("2. Update Product");
                ConsoleHelper.WriteTurquoise("3. Delete Product");
                ConsoleHelper.WriteTurquoise("4. Get Product By ID");
                ConsoleHelper.WriteTurquoise("5. Search Products By Name");
                ConsoleHelper.WriteTurquoise("6. Filter Products By Category");
                ConsoleHelper.WriteTurquoise("7. Sort Products By Price");
                ConsoleHelper.WriteTurquoise("8. Get All Products");
                ConsoleHelper.WriteGold("0. Back");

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
                catch (ValidationException ex)
                {
                    Console.WriteLine($"Validation Error: {ex.Message}");
                }
                catch (NotFoundException ex)
                {
                    Console.WriteLine($"Not Found: {ex.Message}");
                }
                catch (AlreadyExistsException ex)
                {
                    Console.WriteLine($"Duplicate Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected Error: {ex.Message}");
                }



            }
        }


        private void CreateProduct()
        {
            var categories = _categoryController.GetAllCategories();

            if (categories.Count == 0)
            {
                Console.WriteLine("No categories available! Create a category first.");
                return;
            }

            Console.WriteLine("===== AVAILABLE CATEGORIES =====");

            foreach (var category in categories)
            {
                Console.WriteLine($"ID: {category.Id} | Name: {category.CategoryName}");
            }
            string name = InputHelper.ReadString("Enter product name: ");
            int count = InputHelper.ReadInt("Enter product count: ");
            decimal price = InputHelper.ReadDecimal("Enter product price: ");
            int categoryId = InputHelper.ReadInt("Enter category ID: ");
            
            _productController.CreateProduct(name, count, price, categoryId);

            ConsoleHelper.WriteSuccess("✓ Product created successfully!");

        }

        //private void UpdateProduct()
        //{
        //    var categories = _categoryController.GetAllCategories();

        //    if (categories.Count == 0)
        //    {
        //        Console.WriteLine("No categories available! Create a category first.");
        //        return;
        //    }

        //    Console.WriteLine("===== AVAILABLE CATEGORIES =====");

        //    foreach (var category in categories)
        //    {
        //        Console.WriteLine($"ID: {category.Id} | Name: {category.CategoryName}");
        //    }
        //    GetAllProducts();
        //    int productId = InputHelper.ReadInt("Enter product ID: ");
        //    string name = InputHelper.ReadString("Enter new product name: ");
        //    int count = InputHelper.ReadInt("Enter new product count: ");
        //    decimal price = InputHelper.ReadDecimal("Enter new product price: ");
        //    int categoryId = InputHelper.ReadInt("Enter new category ID: ");

        //    _productController.UpdateProduct(productId, name, count, price, categoryId);

        //    Console.WriteLine("Product updated successfully!");
        //}


        private void UpdateProduct()
        {
            var products = _productController.GetAllProducts();

            if (products.Count == 0)
            {
                Console.WriteLine("No products found!");
                return;
            }

            GetAllProducts();

            int productId = InputHelper.ReadInt("Enter product ID: ");

            var product = _productController.GetProductById(productId);

            Console.WriteLine("===== CURRENT PRODUCT DETAILS =====");
            Console.WriteLine($"Name: {product.ProductName}");
            Console.WriteLine($"Count: {product.Count}");
            Console.WriteLine($"Price: {product.Price}");
            Console.WriteLine($"Category: {product.Category.CategoryName}");
            Console.WriteLine($"Category ID: {product.Category.Id}");

            string newName = InputHelper.ReadOptionalString(
                "Enter new name (Enter to keep current): ");

            string countInput = InputHelper.ReadOptionalString(
                "Enter new count (Enter to keep current): ");

            string priceInput = InputHelper.ReadOptionalString(
                "Enter new price (Enter to keep current): ");

            var categories = _categoryController.GetAllCategories();

            Console.WriteLine("===== AVAILABLE CATEGORIES =====");

            foreach (var category in categories)
            {
                Console.WriteLine($"ID: {category.Id} | Name: {category.CategoryName}");
            }

            string categoryIdInput = InputHelper.ReadOptionalString(
                "Enter new category ID (Enter to keep current): ");

            int newCount = product.Count;
            decimal newPrice = product.Price;
            int newCategoryId = product.Category.Id;

            if (!string.IsNullOrWhiteSpace(countInput))
            {
                if (!int.TryParse(countInput, out newCount))
                    throw new ValidationException("Count must be a valid integer!");
            }

            if (!string.IsNullOrWhiteSpace(priceInput))
            {
                if (!decimal.TryParse(priceInput, out newPrice))
                    throw new ValidationException("Price must be a valid decimal number!");
            }

            if (!string.IsNullOrWhiteSpace(categoryIdInput))
            {
                if (!int.TryParse(categoryIdInput, out newCategoryId))
                    throw new ValidationException("Category ID must be a valid integer!");
            }

            if (string.IsNullOrWhiteSpace(newName))
                newName = product.ProductName;

            _productController.UpdateProduct(
                productId,
                newName,
                newCount,
                newPrice,
                newCategoryId);

            ConsoleHelper.WriteSuccess("✓ Product updated successfully!");
        }

        public void DeleteProduct()
        {
            GetAllProducts();
            int productId = InputHelper.ReadInt("Enter product ID: ");

            _productController.DeleteProductById(productId);

            ConsoleHelper.WriteSuccess("✓ Product deleted successfully!");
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
