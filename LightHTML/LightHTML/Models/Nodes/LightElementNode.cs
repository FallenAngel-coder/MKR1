using System;
using System.Collections.Generic;
using System.Text;
using LightHTML.States;

namespace LightHTML.Models.Nodes
{
    public class LightElementNode : LightNode
    {
        private string _tagName;
        private Models.Enums.DisplayType _displayType;
        private Models.Enums.ClosingType _closingType;
        private List<string> _cssClasses;
        private List<LightNode> _children;
        private ElementStateContext _stateContext;

        public LightElementNode(string tagName, Models.Enums.DisplayType displayType = Models.Enums.DisplayType.Block, Models.Enums.ClosingType closingType = Models.Enums.ClosingType.WithClosingTag)
        {
            _tagName = tagName ?? throw new ArgumentNullException(nameof(tagName));
            _displayType = displayType;
            _closingType = closingType;
            _cssClasses = new List<string>();
            _children = new List<LightNode>();
            _stateContext = new ElementStateContext(this);
        }

        public string TagName
        {
            get => _tagName;
            set
            {
                if (_stateContext.CanModify())
                {
                    _tagName = value ?? throw new ArgumentNullException(nameof(value));
                }
                else
                {
                    Console.WriteLine($"Помилка: Не можна змінювати тег в стані {_stateContext.CurrentState.GetStateName()}");
                }
            }
        }

        public Models.Enums.DisplayType DisplayType
        {
            get => _displayType;
            set
            {
                if (_stateContext.CanModify())
                {
                    _displayType = value;
                }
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
        public ElementStateContext StateContext => _stateContext;

        public void AddCSSClass(string className)
        {
            if (_stateContext.CanModify() && !string.IsNullOrEmpty(className) && !_cssClasses.Contains(className))
            {
                _cssClasses.Add(className);
            }
            else if (!_stateContext.CanModify())
            {
                Console.WriteLine($"Помилка: Не можна додавати CSS класи в стані {_stateContext.CurrentState.GetStateName()}");
            }
        }

        public void RemoveCSSClass(string className)
        {
            if (_stateContext.CanModify())
            {
                _cssClasses.Remove(className);
            }
        }

        public void AddChild(LightNode child)
        {
            if (_stateContext.CanAddChild() && child != null)
            {
                _children.Add(child);
            }
            else if (!_stateContext.CanAddChild())
            {
                Console.WriteLine($"Помилка: Не можна додавати дочірні елементи в стані {_stateContext.CurrentState.GetStateName()}");
            }
        }

        public void RemoveChild(LightNode child)
        {
            if (_stateContext.CanRemoveChild())
            {
                _children.Remove(child);
            }
            else if (!_stateContext.CanRemoveChild())
            {
                Console.WriteLine($"Помилка: Не можна видаляти дочірні елементи в стані {_stateContext.CurrentState.GetStateName()}");
            }
        }

        public void ClearChildren()
        {
            if (_stateContext.CanModify())
            {
                _children.Clear();
            }
        }

        private string GetClassAttribute()
        {
            if (_cssClasses.Count == 0)
                return string.Empty;

            return $" class=\"{string.Join(" ", _cssClasses)}\"";
        }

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

        public override string OuterHTML
        {
            get
            {
                StringBuilder sb = new StringBuilder();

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