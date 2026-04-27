using System;
using System.Collections.Generic;
using LightHTML.Models.Nodes;

namespace LightHTML.Visitors
{
    // Відвідувач для збору всіх CSS класів
    public class CSSClassVisitor : ILightNodeVisitor
    {
        private HashSet<string> _allClasses = new HashSet<string>();
        private int _elementsWithClasses = 0;

        public void Visit(LightTextNode textNode)
        {
           
        }

        public void Visit(LightElementNode elementNode)
        {
            if (elementNode.CSSClasses.Count > 0)
            {
                _elementsWithClasses++;
                Console.WriteLine($"  <{elementNode.TagName}> має класи: [{string.Join(", ", elementNode.CSSClasses)}]");

                foreach (var cssClass in elementNode.CSSClasses)
                {
                    _allClasses.Add(cssClass);
                }
            }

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
            Console.WriteLine($"\nСтатистика CSS класів:");
            Console.WriteLine($"  Елементів з класами: {_elementsWithClasses}");
            Console.WriteLine($"  Унікальних класів: {_allClasses.Count}");
            if (_allClasses.Count > 0)
            {
                Console.WriteLine($"  Всі класи: [{string.Join(", ", _allClasses)}]");
            }
        }
    }
}