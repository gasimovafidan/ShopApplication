using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//static class: obyekt yaratmadan metoddan istifadə edə biləcəyik.
//while (true): düzgün input daxil edilənə qədər təkrar soruşur.
//int.TryParse(): input - u int-ə çevirməyə çalışır.
//Çevrilmə uğurlu olarsa, return result ilə nəticəni qaytarır.
//Uğursuz olarsa, error mesajı göstərib yenidən soruşur.

namespace ShopApp.Helpers
{
    public static class InputHelper
    {
        public static int ReadInt(string message)
        {
            while (true)
            {
                ConsoleHelper.WriteInput(message);

                string? input = Console.ReadLine();

                if (int.TryParse(input, out int result))
                {
                    return result;
                }

                ConsoleHelper.WriteError("Invalid input! Please enter a valid integer.");
            }
        }



        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                ConsoleHelper.WriteInput(message);
                string? input = Console.ReadLine();

                if (decimal.TryParse(input, out decimal result))
                {
                    return result;
                }

                ConsoleHelper.WriteError("Invalid input! Please enter a valid decimal number.");
            }
        }


        public static string ReadString(string message)
        {
            while (true)
            {
                ConsoleHelper.WriteInput(message);
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    ConsoleHelper.WriteError("Input cannot be empty! Please try again.");
                    continue;
                }

                return input;
            }
        }



        public static string ReadOptionalString(string message)
        {
            ConsoleHelper.WriteInput(message);
            return Console.ReadLine()?.Trim() ?? string.Empty;// Reads user input, removes leading and trailing spaces, and returns an empty string if input is null.
        }
    }
}
