using System;
using System.Collections.Generic;
using LightHTML.Models.Nodes;

namespace LightHTML.Iterators
{
    // Ітератор для обходу в ширину (BFS)
    public class BreadthFirstIterator : IHtmlIterator
    {
        private Queue<LightNode> _queue;
        private LightNode _root;

        public BreadthFirstIterator(LightNode root)
        {
            _root = root ?? throw new ArgumentNullException(nameof(root));
            _queue = new Queue<LightNode>();
            Reset();
        }

        public bool HasNext()
        {
            return _queue.Count > 0;
        }

        public LightNode Next()
        {
            if (!HasNext())
                throw new InvalidOperationException("No more elements");

            LightNode current = _queue.Dequeue();

            // Якщо це елементний вузол, додаємо всіх дітей в чергу
            if (current is LightElementNode elementNode)
            {
                foreach (var child in elementNode.Children)
                {
                    _queue.Enqueue(child);
                }
            }

            return current;
        }

        public void Reset()
        {
            _queue.Clear();
            _queue.Enqueue(_root);
        }
    }
}