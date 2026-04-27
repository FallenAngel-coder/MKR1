using LightHTML.Commands;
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
        public static void DemonstrateCommands()
        {
            Console.WriteLine("=== Демонстрація Command Pattern ===");

            var invoker = new CommandInvoker();

            // Створюємо початкову структуру
            var root = new LightElementNode("div", DisplayType.Block, ClosingType.WithClosingTag);
            root.AddCSSClass("container");
            Console.WriteLine("Початковий стан:");
            Console.WriteLine(root.OuterHTML);

            // Команда 1: Додаємо текст
            var textNode = new LightTextNode("Hello World");
            var addTextCommand = new AddChildCommand(root, textNode);
            invoker.ExecuteCommand(addTextCommand);
            Console.WriteLine("\nПісля додавання тексту:");
            Console.WriteLine(root.OuterHTML);

            // Команда 2: Додаємо дочірній елемент
            var childDiv = new LightElementNode("div", DisplayType.Block, ClosingType.WithClosingTag);
            childDiv.AddCSSClass("inner");
            var addChildCommand = new AddChildCommand(root, childDiv);
            invoker.ExecuteCommand(addChildCommand);
            Console.WriteLine("\nПісля додавання дочірнього div:");
            Console.WriteLine(root.OuterHTML);

            // Команда 3: Змінюємо текст
            var changeTextCommand = new SetTextCommand(textNode, "Updated Text!");
            invoker.ExecuteCommand(changeTextCommand);
            Console.WriteLine("\nПісля зміни тексту:");
            Console.WriteLine(root.OuterHTML);

            // Команда 4: Додаємо CSS клас
            var addClassCommand = new AddCSSClassCommand(root, "highlighted");
            invoker.ExecuteCommand(addClassCommand);
            Console.WriteLine("\nПісля додавання CSS класу:");
            Console.WriteLine(root.OuterHTML);

            // Показуємо історію
            invoker.ShowHistory();

            // Відміняємо останню команду (видалення класу)
            Console.WriteLine("=== Відміна останньої команди ===");
            invoker.Undo();
            Console.WriteLine("\nПісля Undo:");
            Console.WriteLine(root.OuterHTML);

            // Відміняємо ще одну (повертаємо старий текст)
            Console.WriteLine("\n=== Відміна ще однієї команди ===");
            invoker.Undo();
            Console.WriteLine("\nПісля другого Undo:");
            Console.WriteLine(root.OuterHTML);

            // Повторюємо команду (знову міняємо текст)
            Console.WriteLine("\n=== Повтор команди (Redo) ===");
            invoker.Redo();
            Console.WriteLine("\nПісля Redo:");
            Console.WriteLine(root.OuterHTML);

            // Показуємо фінальну історію
            invoker.ShowHistory();

            // Створюємо складніший приклад з видаленням
            Console.WriteLine("\n=== Приклад з видаленням ===");
            var list = new LightElementNode("ul", DisplayType.Block, ClosingType.WithClosingTag);

            var item1 = new LightElementNode("li", DisplayType.Block, ClosingType.WithClosingTag);
            item1.AddChild(new LightTextNode("Item 1"));

            var item2 = new LightElementNode("li", DisplayType.Block, ClosingType.WithClosingTag);
            item2.AddChild(new LightTextNode("Item 2"));

            var addItem1 = new AddChildCommand(list, item1);
            var addItem2 = new AddChildCommand(list, item2);

            var invoker2 = new CommandInvoker();
            invoker2.ExecuteCommand(addItem1);
            invoker2.ExecuteCommand(addItem2);

            Console.WriteLine("\nПісля додавання елементів:");
            Console.WriteLine(list.OuterHTML);

            var removeCommand = new RemoveChildCommand(list, item1);
            invoker2.ExecuteCommand(removeCommand);

            Console.WriteLine("\nПісля видалення Item 1:");
            Console.WriteLine(list.OuterHTML);

            invoker2.ShowHistory();
        }
    }
}