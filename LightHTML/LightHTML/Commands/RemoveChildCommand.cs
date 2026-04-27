using LightHTML.Models.Nodes;

namespace LightHTML.Commands
{
    // Команда видалення дочірнього елемента
    public class RemoveChildCommand : ICommand
    {
        private LightElementNode _parent;
        private LightNode _child;

        public RemoveChildCommand(LightElementNode parent, LightNode child)
        {
            _parent = parent;
            _child = child;
        }

        public void Execute()
        {
            _parent.RemoveChild(_child);
        }

        public void Undo()
        {
            _parent.AddChild(_child);
        }

        public string GetDescription()
        {
            string childDesc = _child is LightElementNode el ? $"<{el.TagName}>" : $"\"{((LightTextNode)_child).Text}\"";
            string parentDesc = $"<{_parent.TagName}>";
            return $"Remove {childDesc} from {parentDesc}";
        }
    }
}