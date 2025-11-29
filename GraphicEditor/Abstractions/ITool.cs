using GraphicEditor.Models.Shapes;

namespace GraphicEditor.Abstractions
{
    public interface ITool
    {
        string Name { get; }
        void OnMouseDown(double x, double y, IList<IShape> shapes);
        void OnMouseMove(double x, double y, IList<IShape> shapes);
        void OnMouseUp(double x, double y, IList<IShape> shapes);
    }
}