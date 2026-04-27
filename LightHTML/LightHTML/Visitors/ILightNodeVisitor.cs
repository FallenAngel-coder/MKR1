using LightHTML.Models.Nodes;

namespace LightHTML.Visitors
{
    // Інтерфейс відвідувача
    public interface ILightNodeVisitor
    {
        void Visit(LightTextNode textNode);
        void Visit(LightElementNode elementNode);
    }
}