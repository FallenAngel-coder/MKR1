using LightHTML.Visitors;

namespace LightHTML.Models.Nodes
{
    // Базовий абстрактний клас для всіх вузлів розмітки
    public abstract class LightNode
    {
        public abstract string OuterHTML { get; }
        public abstract string InnerHTML { get; }
        public abstract void Accept(ILightNodeVisitor visitor);
    }
}