using LightHTML.Models.Nodes;

namespace LightHTML.States
{
    // Інтерфейс стану елемента
    public interface IElementState
    {
        string GetStateName();
        void Handle(LightElementNode element);
        bool CanAddChild();
        bool CanRemoveChild();
        bool CanModify();
        string Render(LightElementNode element);
    }
}