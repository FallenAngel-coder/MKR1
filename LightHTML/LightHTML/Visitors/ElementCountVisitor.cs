using System;
using System.Collections.Generic;
using LightHTML.Models.Nodes;

namespace LightHTML.Visitors
{
    // Відвідувач для підрахунку елементів по типах
    public class ElementCountVisitor : ILightNodeVisitor
    {
        private Dictionary<string, int> _tagCount = new Dictionary<string, int>();
        private int _totalElements = 0;

        public void Visit(LightTextNode textNode)
        {
            
        }

        public void Visit(LightElementNode elementNode)
        {
            _totalElements++;

            string tag = elementNode.TagName.ToLower();
            if (_tagCount.ContainsKey(tag))
            {
                _tagCount[tag]++;
            }
            else
            {
                _tagCount[tag] = 1;
            }

            Console.WriteLine($"  Елемент: <{elementNode.TagName}>");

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
            Console.WriteLine($"\nСтатистика елементів:");
            Console.WriteLine($"  Всього елементів: {_totalElements}");
            Console.WriteLine("  За тегами:");
            foreach (var pair in _tagCount)
            {
                Console.WriteLine($"    <{pair.Key}>: {pair.Value}");
            }
        }
    }
}