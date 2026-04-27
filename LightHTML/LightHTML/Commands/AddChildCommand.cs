using LightHTML.Models.Nodes;

namespace LightHTML.Commands
{
    // Команда додавання дочірнього елемента
    public class AddChildCommand : ICommand
    {
        private LightElementNode _parent;
        private LightNode _child;

        public AddChildCommand(LightElementNode parent, LightNode child)
        {
            _parent = parent;
            _child = child;
        }

        public void Execute()
        {
            _parent.AddChild(_child);
        }

        public void Undo()
        {
            _parent.RemoveChild(_child);
        }

        public string GetDescription()
        {
            string childDesc = _child is LightElementNode el ? $"<{el.TagName}>" : $"\"{((LightTextNode)_child).Text}\"";
            string parentDesc = $"<{_parent.TagName}>";
            return $"Add {childDesc} to {parentDesc}";
        }
    }
}