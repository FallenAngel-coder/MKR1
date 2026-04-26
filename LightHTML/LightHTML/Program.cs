using System;
using System.Text;
using LightHTML.Models.Nodes;
using LightHTML.Generators;

namespace LightHTML
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Приклад таблиці ===");
            var table = HtmlGenerator.CreateTable();
            Console.WriteLine("Звичайний OuterHTML:");
            Console.WriteLine(table.OuterHTML);
            Console.WriteLine("\nВідформатований HTML:");
            Console.WriteLine(table.GetFormattedHTML());

            Console.WriteLine("\n" + new string('-', 50) + "\n");

            Console.WriteLine("=== Приклад списку ===");
            var list = HtmlGenerator.CreateList();
            Console.WriteLine("Звичайний OuterHTML:");
            Console.WriteLine(list.OuterHTML);
            Console.WriteLine("\nВідформатований HTML:");
            Console.WriteLine(list.GetFormattedHTML());

            Console.WriteLine("\n" + new string('-', 50) + "\n");

            Console.WriteLine("=== Демонстрація типів ===");
            HtmlGenerator.DemonstrateTypes();

            Console.WriteLine("\n" + new string('-', 50) + "\n");

            HtmlGenerator.DemonstrateIterators();
        }
    }
}