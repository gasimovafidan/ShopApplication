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
    public class MainMenu
    {
        private readonly CategoryMenu _categoryMenu;
        private readonly ProductMenu _productMenu;
        private readonly CategoryController _categoryController;

        public MainMenu(CategoryMenu categoryMenu, ProductMenu productMenu, CategoryController categoryController)
        {
            _categoryMenu = categoryMenu;
            _productMenu = productMenu;
            _categoryController = categoryController;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("===== MAIN MENU =====");
                Console.WriteLine("1. Category Operations");
                Console.WriteLine("2. Product Operations");
                Console.WriteLine("0. Exit");

                int choice= InputHelper.ReadInt("Choose an option:");

                switch((MainMenuOptions)choice)
                {
                    case MainMenuOptions.CategoryOptions:
                        _categoryMenu.Show();
                        break;
                    case MainMenuOptions.ProductOptions:
                        if (_categoryController.GetAllCategories().Count == 0)
                        {
                            Console.WriteLine("No categories found! Please create a category first.");
                            break;
                        }

                        _productMenu.Show();
                        break;
                    case MainMenuOptions.Exit:
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid menu option!");
                        break;
                }
            }
        }
    }
}
