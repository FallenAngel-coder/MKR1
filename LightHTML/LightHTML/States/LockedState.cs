using System;
using LightHTML.Models.Nodes;

namespace LightHTML.States
{
    // Стан "Заблокований" - елемент заблоковано для редагування
    public class LockedState : IElementState
    {
        public string GetStateName() => "Locked";

        public void Handle(LightElementNode element)
        {
            Console.WriteLine($"[State] Елемент <{element.TagName}> знаходиться в стані: Заблокований");
        }

        public bool CanAddChild() => false;
        public bool CanRemoveChild() => false;
        public bool CanModify() => false;

        public string Render(LightElementNode element)
        {
            string html = element.OuterHTML;
            return $"<!-- Заблоковано -->{html}<!-- Кінець заблокованого -->";
        }
    }
}