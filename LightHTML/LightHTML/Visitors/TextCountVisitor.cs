using System;
using LightHTML.Models.Nodes;

namespace LightHTML.Visitors
{
    // Відвідувач для підрахунку текстових вузлів
    public class TextCountVisitor : ILightNodeVisitor
    {
        private int _textNodeCount = 0;
        private int _totalTextLength = 0;

        public void Visit(LightTextNode textNode)
        {
            _textNodeCount++;
            _totalTextLength += textNode.Text.Length;
            Console.WriteLine($"  Знайдено текст: '{textNode.Text}' (довжина: {textNode.Text.Length})");
        }

        public void Visit(LightElementNode elementNode)
        {
            Console.WriteLine($"  Відвідуємо елемент: <{elementNode.TagName}> (дітей: {elementNode.ChildCount})");

            foreach (var child in elementNode.Children)
            {
                if (child is LightTextNode textNode)
                {
                    Visit(textNode);
                }
                else if (child is LightElementNode childElement)
                {
                    Visit(childElement);
                }
            }
        }

        public void PrintStatistics()
        {
            Console.WriteLine($"\nСтатистика тексту:");
            Console.WriteLine($"  Всього текстових вузлів: {_textNodeCount}");
            Console.WriteLine($"  Загальна довжина тексту: {_totalTextLength} символів");
        }
    }
}