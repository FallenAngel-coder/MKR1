using System;
using System.Collections.Generic;
using System.Text;
using LightHTML.Visitors;

namespace LightHTML.Models.Nodes
{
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

        public void AddCSSClass(string className)
        {
            if (!string.IsNullOrEmpty(className) && !_cssClasses.Contains(className))
            {
                _cssClasses.Add(className);
            }
        }

        public void RemoveCSSClass(string className)
        {
            _cssClasses.Remove(className);
        }

        public void AddChild(LightNode child)
        {
            if (child != null)
            {
                _children.Add(child);
            }
        }

        public void RemoveChild(LightNode child)
        {
            _children.Remove(child);
        }

        public void ClearChildren()
        {
            _children.Clear();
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

        public override void Accept(ILightNodeVisitor visitor)
        {
            visitor.Visit(this);
        }
    }
}