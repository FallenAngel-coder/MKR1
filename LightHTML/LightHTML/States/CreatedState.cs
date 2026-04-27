using System;
using LightHTML.Models.Nodes;

namespace LightHTML.States
{
    // Стан "Створений" - елемент створено, але ще не додано в DOM
    public class CreatedState : IElementState
    {
        public string GetStateName() => "Created";

        public void Handle(LightElementNode element)
        {
            Console.WriteLine($"[State] Елемент <{element.TagName}> знаходиться в стані: Створений");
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