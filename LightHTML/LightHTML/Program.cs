using System;
using System.Text;
using LightHTML.Models.Nodes;
using LightHTML.Models.Enums;
using LightHTML.States;

namespace LightHTML
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Демонстрація State Pattern ===\n");

            var div = new LightElementNode("div", DisplayType.Block, ClosingType.WithClosingTag);
            Console.WriteLine($"Початковий стан: {div.StateContext.CurrentState.GetStateName()}");

            var textNode = new LightTextNode("Hello State Pattern!");
            div.AddChild(textNode);
            Console.WriteLine($"HTML: {div.OuterHTML}");

            Console.WriteLine("\n--- Вставка в DOM ---");
            div.StateContext.Insert();

            Console.WriteLine("\n--- Блокування ---");
            div.StateContext.Lock();

            Console.WriteLine("\nСпроба змінити заблокований елемент:");
            Console.WriteLine($"Можна змінювати: {div.StateContext.CanModify()}");

            Console.WriteLine("\n--- Розблокування ---");
            div.StateContext.Unlock();
            Console.WriteLine($"Можна змінювати: {div.StateContext.CanModify()}");

            Console.WriteLine("\n--- Видалення ---");
            div.StateContext.Remove();
            Console.WriteLine($"Рендер: {div.StateContext.Render()}");
            Console.WriteLine($"Можна додавати дітей: {div.StateContext.CanAddChild()}");
        }
    }
}