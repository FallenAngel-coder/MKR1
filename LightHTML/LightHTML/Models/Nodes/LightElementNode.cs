using System;
using System.Collections.Generic;
using System.Text;

namespace LightHTML.Models.Nodes
{
    // Клас для елементів розмітки
    public class LightElementNode : LightNode
    {
        private string _tagName;
        private Models.Enums.DisplayType _displayType;
        private Models.Enums.ClosingType _closingType;
        private List<string> _cssClasses;
        private List<LightNode> _children;

        public LightElementNode(string tagName, Models.Enums.DisplayType displayType = Models.Enums.DisplayType.Block, Models.Enums.ClosingType closingType = Models.Enums.ClosingType.WithClosingTag)
        {
            _tagName = tagName ?? throw new ArgumentNullException(nameof(tagName));
            _displayType = displayType;
            _closingType = closingType;
            _cssClasses = new List<string>();
            _children = new List<LightNode>();
            OnCreated(); // Викликаємо хук при створенні
        }

        public string TagName
        {
            get => _tagName;
            set
            {
                _tagName = value ?? throw new ArgumentNullException(nameof(value));
                OnStylesApplied(); // Викликаємо хук при зміні тега
            }
        }

        public Models.Enums.DisplayType DisplayType
        {
            get => _displayType;
            set
            {
                _displayType = value;
                OnStylesApplied(); // Викликаємо хук при зміні типу відображення
            }
        }

        public Models.Enums.ClosingType ClosingType
        {
            get => _closingType;
            set => _closingType = value;
        }

        public IReadOnlyList<string> CSSClasses => _cssClasses.AsReadOnly();
        public int ChildCount => _children.Count;
        public IReadOnlyList<LightNode> Children => _children.AsReadOnly();

        // Додавання CSS класу
        public void AddCSSClass(string className)
        {
            if (!string.IsNullOrEmpty(className) && !_cssClasses.Contains(className))
            {
                _cssClasses.Add(className);
                OnClassListApplied(); // Викликаємо хук при додаванні класу
            }
        }

        // Видалення CSS класу
        public void RemoveCSSClass(string className)
        {
            if (_cssClasses.Remove(className))
            {
                OnClassListApplied(); // Викликаємо хук при видаленні класу
            }
        }

        // Додавання дочірнього елемента
        public void AddChild(LightNode child)
        {
            if (child != null)
            {
                _children.Add(child);
                child.OnInserted(); // Сповіщаємо дочірній елемент про вставку
            }
        }

        // Видалення дочірнього елемента
        public void RemoveChild(LightNode child)
        {
            if (_children.Remove(child))
            {
                child.OnRemoved(); // Сповіщаємо дочірній елемент про видалення
            }
        }

        // Очищення всіх дочірніх елементів
        public void ClearChildren()
        {
            foreach (var child in _children)
            {
                child.OnRemoved(); // Сповіщаємо кожен дочірній елемент про видалення
            }
            _children.Clear();
        }

        // Генерація рядка з CSS класами
        private string GetClassAttribute()
        {
            if (_cssClasses.Count == 0)
                return string.Empty;

            return $" class=\"{string.Join(" ", _cssClasses)}\"";
        }

        // Внутрішній HTML (тільки вміст)
        public override string InnerHTML
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                foreach (var child in _children)
                {
                    sb.Append(child.OuterHTML);
                }
                return sb.ToString();
            }
        }

        // Зовнішній HTML (з тегами)
        public override string OuterHTML
        {
            get
            {
                StringBuilder sb = new StringBuilder();

                // Відкриваючий тег
                sb.Append($"<{_tagName}{GetClassAttribute()}");

                if (_closingType == Models.Enums.ClosingType.SelfClosing)
                {
                    sb.Append(" />");
                }
                else
                {
                    sb.Append(">");
                    sb.Append(InnerHTML);
                    sb.Append($"</{_tagName}>");
                }

                return sb.ToString();
            }
        }

        // Виведення з форматуванням (відступи)
        public string GetFormattedHTML(int indentLevel = 0)
        {
            StringBuilder sb = new StringBuilder();
            string indent = new string(' ', indentLevel * 2);

            sb.Append($"{indent}<{_tagName}{GetClassAttribute()}");

            if (_closingType == Models.Enums.ClosingType.SelfClosing)
            {
                sb.Append(" />");
                return sb.ToString();
            }

            sb.Append(">");

            if (_children.Count > 0)
            {
                sb.AppendLine();

                foreach (var child in _children)
                {
                    if (child is LightTextNode textNode)
                    {
                        // Для текстових вузлів додаємо відступ
                        if (!string.IsNullOrEmpty(textNode.Text.Trim()))
                        {
                            sb.AppendLine($"{indent}  {textNode.Text}");
                        }
                    }
                    else if (child is LightElementNode elementNode)
                    {
                        sb.AppendLine(elementNode.GetFormattedHTML(indentLevel + 1));
                    }
                }

                sb.Append($"{indent}");
            }

            sb.Append($"</{_tagName}>");

            return sb.ToString();
        }

        // Перевизначаємо хуки життєвого циклу для елементів
        public override void OnCreated()
        {
            base.OnCreated();
            Console.WriteLine($"[Lifecycle] Element created: <{_tagName}>");
        }

        public override void OnInserted()
        {
            base.OnInserted();
            Console.WriteLine($"[Lifecycle] Element <{_tagName}> inserted into parent");
        }

        public override void OnRemoved()
        {
            base.OnRemoved();
            Console.WriteLine($"[Lifecycle] Element <{_tagName}> removed from parent");
        }

        public override void OnStylesApplied()
        {
            base.OnStylesApplied();
            Console.WriteLine($"[Lifecycle] Styles applied to <{_tagName}>, display type: {_displayType}");
        }

        public override void OnClassListApplied()
        {
            base.OnClassListApplied();
            Console.WriteLine($"[Lifecycle] Class list updated for <{_tagName}>, classes: [{string.Join(", ", _cssClasses)}]");
        }

        public override void OnTextRendered()
        {
            base.OnTextRendered();
            Console.WriteLine($"[Lifecycle] Text rendered for <{_tagName}>");
        }
    }
}