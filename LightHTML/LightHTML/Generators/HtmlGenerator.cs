using LightHTML.Iterators;
using LightHTML.Models.Enums;
using LightHTML.Models.Nodes;

namespace LightHTML.Generators
{
    // Клас для створення прикладів HTML елементів
    public static class HtmlGenerator
    {
        public static LightElementNode CreateTable()
        {
            var table = new LightElementNode("table", DisplayType.Block, ClosingType.WithClosingTag);
            table.AddCSSClass("data-table");
            table.AddCSSClass("striped");

            var thead = new LightElementNode("thead", DisplayType.Block, ClosingType.WithClosingTag);
            var headerRow = new LightElementNode("tr", DisplayType.Block, ClosingType.WithClosingTag);

            string[] headers = { "Ім'я", "Прізвище", "Вік", "Місто" };
            foreach (var header in headers)
            {
                var th = new LightElementNode("th", DisplayType.Inline, ClosingType.WithClosingTag);
                th.AddChild(new LightTextNode(header));
                headerRow.AddChild(th);
            }

            thead.AddChild(headerRow);
            table.AddChild(thead);

            var tbody = new LightElementNode("tbody", DisplayType.Block, ClosingType.WithClosingTag);

            string[,] data = {
                { "Іван", "Петренко", "25", "Київ" },
                { "Марія", "Коваленко", "30", "Львів" },
                { "Петро", "Сидоренко", "22", "Одеса" }
            };

            for (int i = 0; i < data.GetLength(0); i++)
            {
                var row = new LightElementNode("tr", DisplayType.Block, ClosingType.WithClosingTag);

                for (int j = 0; j < data.GetLength(1); j++)
                {
                    var td = new LightElementNode("td", DisplayType.Inline, ClosingType.WithClosingTag);
                    td.AddChild(new LightTextNode(data[i, j]));
                    row.AddChild(td);
                }

                tbody.AddChild(row);
            }

            table.AddChild(tbody);

            return table;
        }

        public static LightElementNode CreateList()
        {
            var ul = new LightElementNode("ul", DisplayType.Block, ClosingType.WithClosingTag);
            ul.AddCSSClass("menu-list");

            string[] items = { "Головна", "Про нас", "Послуги", "Контакти" };

            foreach (var item in items)
            {
                var li = new LightElementNode("li", DisplayType.Block, ClosingType.WithClosingTag);
                li.AddCSSClass("menu-item");
                li.AddChild(new LightTextNode(item));
                ul.AddChild(li);
            }

            if (ul.Children[2] is LightElementNode servicesLI)
            {
                var subList = new LightElementNode("ul", DisplayType.Block, ClosingType.WithClosingTag);
                subList.AddCSSClass("submenu");

                string[] subItems = { "Веб-розробка", "Мобільні додатки", "UI/UX дизайн" };

                foreach (var subItem in subItems)
                {
                    var subLI = new LightElementNode("li", DisplayType.Block, ClosingType.WithClosingTag);
                    subLI.AddChild(new LightTextNode(subItem));
                    subList.AddChild(subLI);
                }

                servicesLI.AddChild(subList);
            }

            return ul;
        }

        public static void DemonstrateTypes()
        {
            System.Console.WriteLine("Блочний елемент:");
            var div = new LightElementNode("div", DisplayType.Block, ClosingType.WithClosingTag);
            div.AddCSSClass("container");
            div.AddChild(new LightTextNode("Це блочний елемент"));
            System.Console.WriteLine(div.OuterHTML);

            System.Console.WriteLine("\nОдиничний тег:");
            var img = new LightElementNode("img", DisplayType.Inline, ClosingType.SelfClosing);
            img.AddCSSClass("profile-pic");
            System.Console.WriteLine(img.OuterHTML);

            System.Console.WriteLine("\nРядковий елемент:");
            var span = new LightElementNode("span", DisplayType.Inline, ClosingType.WithClosingTag);
            span.AddCSSClass("highlight");
            span.AddChild(new LightTextNode("рядковий текст"));
            System.Console.WriteLine(span.OuterHTML);

            System.Console.WriteLine("\nКомбінований приклад:");
            var paragraph = new LightElementNode("p", DisplayType.Block, ClosingType.WithClosingTag);
            paragraph.AddCSSClass("text");

            paragraph.AddChild(new LightTextNode("Це "));

            var bold = new LightElementNode("strong", DisplayType.Inline, ClosingType.WithClosingTag);
            bold.AddChild(new LightTextNode("важливий"));
            paragraph.AddChild(bold);

            paragraph.AddChild(new LightTextNode(" текст з "));

            var link = new LightElementNode("a", DisplayType.Inline, ClosingType.WithClosingTag);
            link.AddCSSClass("link");
            link.AddChild(new LightTextNode("посиланням"));
            paragraph.AddChild(link);

            paragraph.AddChild(new LightTextNode("."));

            System.Console.WriteLine(paragraph.OuterHTML);
        }
        public static void DemonstrateIterators()
        {
            Console.WriteLine("=== Демонстрація Iterator Pattern ===");

            // Створюємо тестову структуру
            var root = new LightElementNode("html", DisplayType.Block, ClosingType.WithClosingTag);

            var head = new LightElementNode("head", DisplayType.Block, ClosingType.WithClosingTag);
            var title = new LightElementNode("title", DisplayType.Block, ClosingType.WithClosingTag);
            title.AddChild(new LightTextNode("Iterator Demo"));
            head.AddChild(title);

            var body = new LightElementNode("body", DisplayType.Block, ClosingType.WithClosingTag);
            var div1 = new LightElementNode("div", DisplayType.Block, ClosingType.WithClosingTag);
            div1.AddCSSClass("container");
            div1.AddChild(new LightTextNode("Div 1"));

            var div2 = new LightElementNode("div", DisplayType.Block, ClosingType.WithClosingTag);
            div2.AddCSSClass("wrapper");
            div2.AddChild(new LightTextNode("Div 2"));
            div2.AddChild(div1);

            var span = new LightElementNode("span", DisplayType.Inline, ClosingType.WithClosingTag);
            span.AddChild(new LightTextNode("Span text"));
            div1.AddChild(span);

            body.AddChild(div2);
            root.AddChild(head);
            root.AddChild(body);

            // Обхід в глибину (DFS)
            Console.WriteLine("\n1. Обхід в глибину (Depth-First Search):");
            Console.WriteLine(new string('-', 40));
            var dfsIterator = new DepthFirstIterator(root);
            int dfsCount = 0;
            while (dfsIterator.HasNext())
            {
                var node = dfsIterator.Next();
                dfsCount++;
                Console.Write($"{dfsCount}. ");

                if (node is LightElementNode elementNode)
                {
                    Console.WriteLine($"Element: <{elementNode.TagName}> (children: {elementNode.ChildCount})");
                }
                else if (node is LightTextNode textNode)
                {
                    Console.WriteLine($"Text: \"{textNode.Text}\"");
                }
            }

            // Обхід в ширину (BFS)
            Console.WriteLine("\n2. Обхід в ширину (Breadth-First Search):");
            Console.WriteLine(new string('-', 40));
            var bfsIterator = new BreadthFirstIterator(root);
            int bfsCount = 0;
            while (bfsIterator.HasNext())
            {
                var node = bfsIterator.Next();
                bfsCount++;
                Console.Write($"{bfsCount}. ");

                if (node is LightElementNode elementNode)
                {
                    Console.WriteLine($"Element: <{elementNode.TagName}> (children: {elementNode.ChildCount})");
                }
                else if (node is LightTextNode textNode)
                {
                    Console.WriteLine($"Text: \"{textNode.Text}\"");
                }
            }

            Console.WriteLine($"\nВсього вузлів: DFS={dfsCount}, BFS={bfsCount}");
        }
    }
}