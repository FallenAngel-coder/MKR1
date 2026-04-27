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

            Console.WriteLine("\n" + new string('-', 50) + "\n");

            HtmlGenerator.DemonstrateCommands();
        }
    }
}