using LightHTML.Visitors;

namespace LightHTML.Models.Nodes
{
    // Клас для текстових вузлів
    public class LightTextNode : LightNode
    {
        private string _text;

        public LightTextNode(string text)
        {
            _text = text ?? string.Empty;
        }

        public string Text
        {
            get => _text;
            set => _text = value ?? string.Empty;
        }

        public override string OuterHTML => _text;
        public override string InnerHTML => _text;

        public override string ToString() => _text;

        public override void Accept(ILightNodeVisitor visitor)
        {
            visitor.Visit(this);
        }
    }
}