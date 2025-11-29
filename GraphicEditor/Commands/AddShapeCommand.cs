using GraphicEditor.Abstractions;
using System.Collections.ObjectModel;

namespace GraphicEditor.Commands
{
    public class AddShapeCommand : IAppCommand
    {
        private readonly ObservableCollection<GraphicEditor.Abstractions.IShape> _collection;
        private readonly GraphicEditor.Abstractions.IShape _shape;
        private readonly int _index; 

        public AddShapeCommand(ObservableCollection<GraphicEditor.Abstractions.IShape> collection, GraphicEditor.Abstractions.IShape shape, int index = -1)
        {
            _collection = collection;
            _shape = shape;
            _index = index;
        }
        public void Execute()
        {
            if (!_collection.Contains(_shape))
            {
                if (_index >= 0 && _index <= _collection.Count)
                    _collection.Insert(_index, _shape);
                else
                    _collection.Add(_shape);
            }
        }

        public void UnExecute()
        {
            _collection.Remove(_shape);
        }
    }
}