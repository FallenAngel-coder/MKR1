using System;
using LightHTML.Models.Nodes;

namespace LightHTML.States
{
    // Контекст для управління станами елемента
    public class ElementStateContext
    {
        private IElementState _currentState;
        private LightElementNode _element;

        public ElementStateContext(LightElementNode element)
        {
            _element = element;
            _currentState = new CreatedState();
            _currentState.Handle(element);
        }

        public IElementState CurrentState
        {
            get => _currentState;
        }

        public void SetState(IElementState newState)
        {
            _currentState = newState;
            _currentState.Handle(_element);
        }

        public void Insert()
        {
            if (_currentState.GetStateName() == "Created" || _currentState.GetStateName() == "Removed")
            {
                SetState(new InsertedState());
            }
            else
            {
                Console.WriteLine($"Неможливо вставити елемент в стані: {_currentState.GetStateName()}");
            }
        }

        public void Remove()
        {
            if (_currentState.GetStateName() == "Inserted")
            {
                SetState(new RemovedState());
            }
            else
            {
                Console.WriteLine($"Неможливо видалити елемент в стані: {_currentState.GetStateName()}");
            }
        }

        public void Lock()
        {
            if (_currentState.GetStateName() == "Inserted")
            {
                SetState(new LockedState());
            }
            else
            {
                Console.WriteLine($"Неможливо заблокувати елемент в стані: {_currentState.GetStateName()}");
            }
        }

        public void Unlock()
        {
            if (_currentState.GetStateName() == "Locked")
            {
                SetState(new InsertedState());
            }
            else
            {
                Console.WriteLine($"Елемент не заблокований. Поточний стан: {_currentState.GetStateName()}");
            }
        }

        public bool CanAddChild()
        {
            return _currentState.CanAddChild();
        }

        public bool CanRemoveChild()
        {
            return _currentState.CanRemoveChild();
        }

        public bool CanModify()
        {
            return _currentState.CanModify();
        }

        public string Render()
        {
            return _currentState.Render(_element);
        }
    }
}