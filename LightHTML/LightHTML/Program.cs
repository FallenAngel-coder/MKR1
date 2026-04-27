using System;
using System.Text;
using LightHTML.Models.Nodes;
using LightHTML.Models.Enums;
using LightHTML.Visitors;

namespace LightHTML
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Демонстрація Visitor Pattern ===\n");

            var html = CreateTestDocument();
            Console.WriteLine("Вихідний HTML:");
            Console.WriteLine(html.OuterHTML);
            Console.WriteLine();

            Console.WriteLine("1. TextCountVisitor - підрахунок тексту:");
            var textCounter = new TextCountVisitor();
            html.Accept(textCounter);
            textCounter.PrintStatistics();

            Console.WriteLine(new string('-', 50));

            Console.WriteLine("\n2. ElementCountVisitor - підрахунок елементів:");
            var elementCounter = new ElementCountVisitor();
            html.Accept(elementCounter);
            elementCounter.PrintStatistics();

            Console.WriteLine(new string('-', 50));

            Console.WriteLine("\n3. CSSClassVisitor - збір CSS класів:");
            var cssVisitor = new CSSClassVisitor();
            html.Accept(cssVisitor);
            cssVisitor.PrintStatistics();

            Console.WriteLine(new string('-', 50));

            Console.WriteLine("\n4. FormattingVisitor - форматування HTML:");
            var formatter = new FormattingVisitor();
            html.Accept(formatter);
            Console.WriteLine(formatter.GetFormattedHTML());
        }

        static LightElementNode CreateTestDocument()
        {
            var html = new LightElementNode("html");

            var head = new LightElementNode("head");
            var title = new LightElementNode("title");
            title.AddChild(new LightTextNode("Visitor Pattern Demo"));
            head.AddChild(title);

            var body = new LightElementNode("body");
            body.AddCSSClass("main-body");

            var header = new LightElementNode("header");
            header.AddCSSClass("header");
            header.AddCSSClass("top");
            var h1 = new LightElementNode("h1");
            h1.AddChild(new LightTextNode("Ласкаво просимо!"));
            header.AddChild(h1);

            var main = new LightElementNode("main");
            main.AddCSSClass("content");

            var p1 = new LightElementNode("p");
            p1.AddChild(new LightTextNode("Це перший параграф."));

            var p2 = new LightElementNode("p");
            p2.AddCSSClass("highlight");
            p2.AddChild(new LightTextNode("Це другий параграф з класом."));

            var list = new LightElementNode("ul");
            list.AddCSSClass("menu");

            for (int i = 1; i <= 3; i++)
            {
                var li = new LightElementNode("li");
                li.AddChild(new LightTextNode($"Пункт {i}"));
                list.AddChild(li);
            }

            main.AddChild(p1);
            main.AddChild(p2);
            main.AddChild(list);

            var footer = new LightElementNode("footer");
            footer.AddChild(new LightTextNode("© 2024"));

            body.AddChild(header);
            body.AddChild(main);
            body.AddChild(footer);

            html.AddChild(head);
            html.AddChild(body);

            return html;
        }
    }
}