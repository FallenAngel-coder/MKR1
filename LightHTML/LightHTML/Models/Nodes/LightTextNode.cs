using System;

namespace LightHTML.Models.Nodes
{
    // Клас для текстових вузлів
    public class LightTextNode : LightNode
    {
        private string _text;

        public LightTextNode(string text)
        {
            _text = text ?? string.Empty;
            OnCreated(); // Викликаємо хук при створенні
        }

        public string Text
        {
            get => _text;
            set
            {
                _text = value ?? string.Empty;
                OnTextRendered(); // Викликаємо хук при зміні тексту
            }
        }

        public override string OuterHTML
        {
            get
            {
                OnTextRendered(); // Викликаємо хук перед рендерингом
                return _text;
            }
        }

        public override string InnerHTML
        {
            get
            {
                OnTextRendered(); // Викликаємо хук перед рендерингом
                return _text;
            }
        }

        public override string ToString() => _text;

        // Перевизначаємо хуки для текстового вузла
        public override void OnCreated()
        {
            base.OnCreated();
            Console.WriteLine($"[Lifecycle] TextNode created with text: '{(_text.Length > 20 ? _text.Substring(0, 20) + "..." : _text)}'");
        }

        public override void OnInserted()
        {
            base.OnInserted();
            Console.WriteLine($"[Lifecycle] TextNode inserted into parent: '{(_text.Length > 20 ? _text.Substring(0, 20) + "..." : _text)}'");
        }

        public override void OnRemoved()
        {
            base.OnRemoved();
            Console.WriteLine($"[Lifecycle] TextNode removed: '{(_text.Length > 20 ? _text.Substring(0, 20) + "..." : _text)}'");
        }

        public override void OnTextRendered()
        {
            base.OnTextRendered();
            Console.WriteLine($"[Lifecycle] Text rendered: '{(_text.Length > 20 ? _text.Substring(0, 20) + "..." : _text)}'");
        }
    }
}