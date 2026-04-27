using LightHTML.Models.Nodes;

namespace LightHTML.Commands
{
    // Команда додавання CSS класу
    public class AddCSSClassCommand : ICommand
    {
        private LightElementNode _element;
        private string _className;

        public AddCSSClassCommand(LightElementNode element, string className)
        {
            _element = element;
            _className = className;
        }

        public void Execute()
        {
            _element.AddCSSClass(_className);
        }

        public void Undo()
        {
            _element.RemoveCSSClass(_className);
        }

        public string GetDescription()
        {
            return $"Add CSS class \"{_className}\" to <{_element.TagName}>";
        }
    }
}