using System;
using System.Collections.Generic;

namespace LightHTML.Commands
{
    // Клас для управління командами (відміна/повтор)
    public class CommandInvoker
    {
        private Stack<ICommand> _undoStack;
        private Stack<ICommand> _redoStack;
        private int _maxHistorySize;

        public CommandInvoker(int maxHistorySize = 50)
        {
            _undoStack = new Stack<ICommand>();
            _redoStack = new Stack<ICommand>();
            _maxHistorySize = maxHistorySize;
        }

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear(); 

            if (_undoStack.Count > _maxHistorySize)
            {
                var tempStack = new Stack<ICommand>();
                for (int i = 0; i < _maxHistorySize; i++)
                {
                    tempStack.Push(_undoStack.Pop());
                }
                _undoStack.Clear();
                while (tempStack.Count > 0)
                {
                    _undoStack.Push(tempStack.Pop());
                }
            }

            Console.WriteLine($"[Command] Executed: {command.GetDescription()}");
        }

        public void Undo()
        {
            if (_undoStack.Count > 0)
            {
                ICommand command = _undoStack.Pop();
                command.Undo();
                _redoStack.Push(command);
                Console.WriteLine($"[Command] Undone: {command.GetDescription()}");
            }
            else
            {
                Console.WriteLine("[Command] Nothing to undo");
            }
        }

        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                ICommand command = _redoStack.Pop();
                command.Execute();
                _undoStack.Push(command);
                Console.WriteLine($"[Command] Redone: {command.GetDescription()}");
            }
            else
            {
                Console.WriteLine("[Command] Nothing to redo");
            }
        }

        public int UndoCount => _undoStack.Count;
        public int RedoCount => _redoStack.Count;

        public void ClearHistory()
        {
            _undoStack.Clear();
            _redoStack.Clear();
            Console.WriteLine("[Command] History cleared");
        }

        public void ShowHistory()
        {
            Console.WriteLine("\n=== Command History ===");
            Console.WriteLine($"Undo stack ({_undoStack.Count} commands):");
            foreach (var cmd in _undoStack)
            {
                Console.WriteLine($"  - {cmd.GetDescription()}");
            }
            Console.WriteLine($"Redo stack ({_redoStack.Count} commands):");
            foreach (var cmd in _redoStack)
            {
                Console.WriteLine($"  - {cmd.GetDescription()}");
            }
            Console.WriteLine();
        }
    }
}