using GraphicEditor.Abstractions;
using GraphicEditor.Models.Shapes;

namespace GraphicEditor.Models.Shapes
{
    public class TriangleShape : Shape
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public string Color { get; set; } = "Green";

        public TriangleShape()
        {
            Name = "Triangle";
        }
        public override void Draw(IRenderer renderer)
        {
            renderer.DrawTriangle(X, Y, Width, Height, Color, StrokeThickness);
        }

        public override object Clone()
        {
            return MemberwiseClone();
        }
    }
}