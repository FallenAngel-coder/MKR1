using System;
using System.Collections.Generic;
using LightHTML.Models.Nodes;

namespace LightHTML.Iterators
{
    // Ітератор для обходу в глибину (DFS)
    public class DepthFirstIterator : IHtmlIterator
    {
        private Stack<LightNode> _stack;
        private LightNode _root;

        public DepthFirstIterator(LightNode root)
        {
            _root = root ?? throw new ArgumentNullException(nameof(root));
            _stack = new Stack<LightNode>();
            Reset();
        }

        public bool HasNext()
        {
            return _stack.Count > 0;
        }

        public LightNode Next()
        {
            if (!HasNext())
                throw new InvalidOperationException("No more elements");

            LightNode current = _stack.Pop();

            // Якщо це елементний вузол, додаємо всіх дітей в стек
            if (current is LightElementNode elementNode)
            {
                // Додаємо дітей в зворотньому порядку, щоб перший йшов першим
                var children = elementNode.Children;
                for (int i = children.Count - 1; i >= 0; i--)
                {
                    _stack.Push(children[i]);
                }
            }

            return current;
        }

        public void Reset()
        {
            _stack.Clear();
            _stack.Push(_root);
        }
    }
}