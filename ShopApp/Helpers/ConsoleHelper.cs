using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ShopApp.Helpers
{
    public static class ConsoleHelper
    {
        //public static void WritePink(string message)
        //{
        //    Console.ForegroundColor = ConsoleColor.Magenta;
        //    Console.WriteLine(message);
        //    Console.ResetColor();
        //}

        public static void WritePurple(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void WriteTurquoise(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void WriteGold(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void WriteSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void WriteWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void WritePink(string message)
        {
            Console.Write("\u001b[38;2;255;105;180m");
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void WriteInput(string message)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("\u001b[38;2;200;162;200m");
            Console.Write(message);
            Console.Write("\u001b[0m");
        }
    }
}

