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
                ConsoleHelper.WritePink("╔══════════════════════════════════╗");
                ConsoleHelper.WritePink("         SHOP APPLICATION");
                ConsoleHelper.WritePink("╚══════════════════════════════════╝");
                ConsoleHelper.WritePink("   Welcome to Shop Management System!");
                Console.WriteLine();

                ConsoleHelper.WriteTurquoise("1. Category Operations");
                ConsoleHelper.WriteTurquoise("2. Product Operations");
                ConsoleHelper.WriteGold("0. Exit");

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write(" Choose an option: ");
                Console.ResetColor();

                int choice= InputHelper.ReadInt("");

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
                        ConsoleHelper.WritePink("Thank you for using Shop Application! ");
                        return;
                    default:
                        ConsoleHelper.WriteError("Invalid menu option!");
                        break;
                }
            }
        }
    }
}
