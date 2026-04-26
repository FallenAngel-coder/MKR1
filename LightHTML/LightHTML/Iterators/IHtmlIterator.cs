using LightHTML.Models.Nodes;

namespace LightHTML.Iterators
{
    // Інтерфейс ітератора для обходу HTML дерева
    public interface IHtmlIterator
    {
        bool HasNext();
        LightNode Next();
        void Reset();
    }
}