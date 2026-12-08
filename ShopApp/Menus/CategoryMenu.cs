using ShopApp.Application.Exceptions;
using ShopApp.Controller;
using ShopApp.Enums;
using ShopApp.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Menus
{
    public class CategoryMenu
    {
        private readonly CategoryController _categoryController;
        private readonly ProductController _productController;
        public CategoryMenu(CategoryController categoryController, ProductController productController)
        {
            _categoryController = categoryController;
            _productController = productController;
        }

        public void Show()
        {
            while (true)
            {
                ConsoleHelper.WritePink("╔══════════════════════════════╗");
                ConsoleHelper.WritePink("       CATEGORY MENU");
                ConsoleHelper.WritePink("╚══════════════════════════════╝");
                ConsoleHelper.WriteTurquoise("1. Create Category");
                ConsoleHelper.WriteTurquoise("2. Update Category");
                ConsoleHelper.WriteTurquoise("3. Delete Category");
                ConsoleHelper.WriteTurquoise("4. Get Category By ID");
                ConsoleHelper.WriteTurquoise("5. Sort Categories By Name");
                ConsoleHelper.WriteTurquoise("6. Search Categories By Name");
                ConsoleHelper.WriteTurquoise("7. Get All Categories");
                ConsoleHelper.WriteGold("0. Back");

                int choice = InputHelper.ReadInt("Choose an option: ");

                try
                {
                    switch ((CategoryMenuOptions)choice)
                    {
                        case CategoryMenuOptions.CreateCategory:
                            CreateCategory();
                            break;
                        case CategoryMenuOptions.UpdateCategory:
                            UpdateCategory();
                            break;
                        case CategoryMenuOptions.DeleteCategory:
                            DeleteCategory();
                            break;
                        case CategoryMenuOptions.GetCategoryById:
                            GetCategoryById();
                            break;
                        case CategoryMenuOptions.SortCategoriesByName:
                            SortCategoriesByName();
                            break;
                        case CategoryMenuOptions.SearchCategoriesByName:
                            SearchCategoriesByName();
                            break;
                        case CategoryMenuOptions.GetAllCategories:
                            GetAllCategories();
                            break;
                        case CategoryMenuOptions.Back:
                            return;

                        default:
                            ConsoleHelper.WriteError("Invalid menu option!");
                            break;
                    }
                }
                catch (ValidationException ex)
                {
                    ConsoleHelper.WriteError($"Validation Error: {ex.Message}");
                }
                catch (NotFoundException ex)
                {
                    ConsoleHelper.WriteError($"Not Found: {ex.Message}");
                }
                catch (AlreadyExistsException ex)
                {
                    ConsoleHelper.WriteError($"Duplicate Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleHelper.WriteError($"Unexpected Error: {ex.Message}");
                }
            }
        }

        private void CreateCategory()
        {
            while (true)
            {
                string categoryName = InputHelper.ReadString("Enter category name: ");

                try
                {
                    _categoryController.CreateCategory(categoryName);

                    ConsoleHelper.WriteSuccess("✓ Category created successfully!");
                    break;
                }
                catch (ValidationException ex)
                {
                    ConsoleHelper.WriteError(ex.Message);
                }
                catch (AlreadyExistsException ex)
                {
                    ConsoleHelper.WriteError(ex.Message);
                }
            }
        }

        //private void UpdateCategory()
        //{
        //    GetAllCategories();
        //    int categoryId = InputHelper.ReadInt("Enter category ID:");
        //    string newName= InputHelper.ReadString("Enter new category name: ");

        //    _categoryController.UpdateCategory(categoryId, newName);

        //    Console.WriteLine("Category updated successfully!");
        //}


        private void UpdateCategory()
        {
            var categories = _categoryController.GetAllCategories();

            if (categories.Count == 0)
            {
                Console.WriteLine("No categories found!");
                return;
            }

            GetAllCategories();

            int categoryId = InputHelper.ReadInt("Enter category ID: ");

            var category = _categoryController.GetCategoryById(categoryId);

            Console.WriteLine($"Current category name: {category.CategoryName}");

            while (true)
            {
                string newName = InputHelper.ReadOptionalString(
                    "Enter new category name (press Enter to keep current): ");

                if (string.IsNullOrWhiteSpace(newName))
                {
                    ConsoleHelper.WriteSuccess("✓ Category name remains unchanged!");
                    break;
                }

                try
                {
                    _categoryController.UpdateCategory(categoryId, newName);

                    ConsoleHelper.WriteSuccess("✓ Category updated successfully!");
                    break;
                }
                catch (ValidationException ex)
                {
                    ConsoleHelper.WriteError(ex.Message);
                }
                catch (AlreadyExistsException ex)
                {
                    ConsoleHelper.WriteError(ex.Message);
                }
            }
        }


        //private void DeleteCategory()
        //{
        //    GetAllCategories();
        //    int categoryId = InputHelper.ReadInt("Enter category ID: ");

        //    _categoryController.DeleteCategoryById(categoryId);

        //    Console.WriteLine("Category deleted successfully!");
        //}


        private void DeleteCategory()
        {
            var categories = _categoryController.GetAllCategories();

            if (categories.Count == 0)
            {
                Console.WriteLine("No categories found!");
                return;
            }

            GetAllCategories();

            int categoryId = InputHelper.ReadInt("Enter category ID: ");

            var category = _categoryController.GetCategoryById(categoryId);

            var products = _productController.GetAllProducts()
                .Where(p => p.Category != null && p.Category.Id == categoryId)
                .ToList();

            if (products.Count > 0)
            {
                Console.WriteLine($"Category '{category.CategoryName}' contains {products.Count} product(s)!");
                Console.WriteLine("Deleting this category will also delete all its products.");

                Console.Write("Are you sure you want to continue? (Y/N): ");

                string confirmation = Console.ReadLine()?.Trim().ToUpper() ?? "";

                if (confirmation == "N")
                {
                    ConsoleHelper.WriteWarning(" Category deletion cancelled!");
                    return;
                }

                if (confirmation != "Y")
                {
                    Console.WriteLine("Invalid choice! Deletion cancelled.");
                    return;
                }
            }

            _categoryController.DeleteCategoryById(categoryId);

            ConsoleHelper.WriteSuccess("✓ Category and its products deleted successfully!");
        }

        private void GetCategoryById()
        {
            while (true)
            {
                int categoryId = InputHelper.ReadInt("Enter category ID: ");

                try
                {
                    var category = _categoryController.GetCategoryById(categoryId);

                    Console.WriteLine("===== CATEGORY DETAILS =====");
                    Console.WriteLine($"ID: {category.Id}");
                    Console.WriteLine($"Name: {category.CategoryName}");
                    Console.WriteLine($"Created At: {category.CreatedAt}");

                    break;
                }
                catch (NotFoundException ex)
                {
                    ConsoleHelper.WriteError(ex.Message);
                }
                catch (ValidationException ex)
                {
                    ConsoleHelper.WriteError(ex.Message);
                }
            }
        }

        private void SortCategoriesByName()
        {
            var categories= _categoryController.SortCategoriesByName();
            if (categories.Count == 0)
            {
                Console.WriteLine("No categories found!");
                return;
            }

            Console.WriteLine("===== SORTED CATEGORIES =====");

            foreach (var category in categories)
            {
                Console.WriteLine(
                    $"ID: {category.Id} | Name: {category.CategoryName} | Created At: {category.CreatedAt}");
            }
        }

        //private void SearchCategoriesByName()
        //{
        //    string searchTerm = InputHelper.ReadString("Enter category name to search:");

        //    var categories= _categoryController.SearchCategoriesByName(searchTerm);
        //    if (categories.Count == 0)
        //    {
        //        Console.WriteLine("No matching categories found!");
        //        return;
        //    }
        //    Console.WriteLine("===== SEARCH RESULTS =====");

        //    foreach (var category in categories)
        //    {
        //        Console.WriteLine(
        //            $"ID: {category.Id} | Name: {category.CategoryName} | Created At: {category.CreatedAt}");
        //    }
        //}


        private void SearchCategoriesByName()
        {
            string searchTerm = InputHelper.ReadOptionalString("Enter category name to search: ");

            var categories = string.IsNullOrWhiteSpace(searchTerm)
                ? _categoryController.GetAllCategories()//true
                : _categoryController.SearchCategoriesByName(searchTerm);//false

            if (categories.Count == 0)
            {
                Console.WriteLine("No categories found!");
                return;
            }

            Console.WriteLine("===== SEARCH RESULTS =====");

            foreach (var category in categories)
            {
                Console.WriteLine(
                    $"ID: {category.Id} | Name: {category.CategoryName} | Created At: {category.CreatedAt}");
            }
        }


        private void GetAllCategories()
        {
            var categories = _categoryController.GetAllCategories();

            if (categories.Count == 0)
            {
                Console.WriteLine("No categories found!");
                return;
            }

            Console.WriteLine("===== ALL CATEGORIES =====");

            foreach (var category in categories)
            {
                Console.WriteLine(
                    $"ID: {category.Id} | Name: {category.CategoryName} | Created At: {category.CreatedAt}");
            }
        }
    }
}
