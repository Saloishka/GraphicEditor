using GraphicEditor.Abstractions;
using System.Collections.Generic;

namespace GraphicEditor.Services.UndoRedo
{
    public class HistoryService
    {
        private readonly Stack<IAppCommand> _undoStack = new Stack<IAppCommand>();
        private readonly Stack<IAppCommand> _redoStack = new Stack<IAppCommand>();

        public void AddCommand(IAppCommand command)
        {
            _undoStack.Push(command);
            _redoStack.Clear(); 
        }

        public void Undo()
        {
            if (_undoStack.Count > 0)
            {
                var cmd = _undoStack.Pop();
                cmd.UnExecute();
                _redoStack.Push(cmd);
            }
        }

        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                var cmd = _redoStack.Pop();
                cmd.Execute();
                _undoStack.Push(cmd);
            }
        }

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;
    }
}