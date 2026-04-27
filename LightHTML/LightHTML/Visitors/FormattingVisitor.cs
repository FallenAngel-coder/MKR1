using System;
using System.Text;
using LightHTML.Models.Nodes;

namespace LightHTML.Visitors
{
    // Відвідувач для форматування HTML з відступами
    public class FormattingVisitor : ILightNodeVisitor
    {
        private StringBuilder _result;
        private int _indentLevel;

        public FormattingVisitor()
        {
            _result = new StringBuilder();
            _indentLevel = 0;
        }

        public void Visit(LightTextNode textNode)
        {
            string indent = new string(' ', _indentLevel * 2);
            if (!string.IsNullOrEmpty(textNode.Text.Trim()))
            {
                _result.AppendLine($"{indent}{textNode.Text}");
            }
        }

        public void Visit(LightElementNode elementNode)
        {
            string indent = new string(' ', _indentLevel * 2);

            string classes = elementNode.CSSClasses.Count > 0
                ? $" class=\"{string.Join(" ", elementNode.CSSClasses)}\""
                : "";

            if (elementNode.ClosingType == Models.Enums.ClosingType.SelfClosing)
            {
                _result.AppendLine($"{indent}<{elementNode.TagName}{classes} />");
            }
            else
            {
                _result.AppendLine($"{indent}<{elementNode.TagName}{classes}>");

                _indentLevel++;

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

                _indentLevel--;

                _result.AppendLine($"{indent}</{elementNode.TagName}>");
            }
        }

        public string GetFormattedHTML()
        {
            return _result.ToString();
        }
    }
}