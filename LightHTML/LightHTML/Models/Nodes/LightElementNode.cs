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
        }

        public string TagName
        {
            get => _tagName;
            set => _tagName = value ?? throw new ArgumentNullException(nameof(value));
        }

        public Models.Enums.DisplayType DisplayType
        {
            get => _displayType;
            set => _displayType = value;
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
            }
        }

        // Видалення CSS класу
        public void RemoveCSSClass(string className)
        {
            _cssClasses.Remove(className);
        }

        // Додавання дочірнього елемента
        public void AddChild(LightNode child)
        {
            if (child != null)
            {
                _children.Add(child);
            }
        }

        // Видалення дочірнього елемента
        public void RemoveChild(LightNode child)
        {
            _children.Remove(child);
        }

        // Очищення всіх дочірніх елементів
        public void ClearChildren()
        {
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
    }
}