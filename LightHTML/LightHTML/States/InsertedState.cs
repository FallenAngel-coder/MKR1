using System;
using LightHTML.Models.Nodes;

namespace LightHTML.States
{
    // Стан "Вставлений" - елемент додано в DOM
    public class InsertedState : IElementState
    {
        public string GetStateName() => "Inserted";

        public void Handle(LightElementNode element)
        {
            Console.WriteLine($"[State] Елемент <{element.TagName}> знаходиться в стані: Вставлений в DOM");
        }

        public bool CanAddChild() => true;
        public bool CanRemoveChild() => true;
        public bool CanModify() => true;

        public string Render(LightElementNode element)
        {
            return element.OuterHTML;
        }
    }
}