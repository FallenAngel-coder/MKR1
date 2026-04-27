using LightHTML.Models.Nodes;

namespace LightHTML.Commands
{
    // Команда зміни тексту
    public class SetTextCommand : ICommand
    {
        private LightTextNode _textNode;
        private string _newText;
        private string _oldText;

        public SetTextCommand(LightTextNode textNode, string newText)
        {
            _textNode = textNode;
            _newText = newText;
            _oldText = textNode.Text;
        }

        public void Execute()
        {
            _textNode.Text = _newText;
        }

        public void Undo()
        {
            _textNode.Text = _oldText;
        }

        public string GetDescription()
        {
            return $"Change text from \"{_oldText}\" to \"{_newText}\"";
        }
    }
}