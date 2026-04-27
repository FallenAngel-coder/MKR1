using System;
using LightHTML.Models.Nodes;

namespace LightHTML.States
{
    // Стан "Видалений" - елемент видалено з DOM
    public class RemovedState : IElementState
    {
        public string GetStateName() => "Removed";

        public void Handle(LightElementNode element)
        {
            Console.WriteLine($"[State] Елемент <{element.TagName}> знаходиться в стані: Видалений з DOM");
        }

        public bool CanAddChild() => false;
        public bool CanRemoveChild() => false;
        public bool CanModify() => false;

        public string Render(LightElementNode element)
        {
            return $"<!-- Елемент <{element.TagName}> видалено -->";
        }
    }
}