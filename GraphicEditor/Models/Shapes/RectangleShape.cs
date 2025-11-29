using GraphicEditor.Abstractions;

namespace GraphicEditor.Models.Shapes
{
    public class RectangleShape : Shape
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public string Color { get; set; } = "Blue"; 

        public RectangleShape()
        {
            Name = "Rectangle";
        }

        public override void Draw(IRenderer renderer)
        {
            renderer.DrawRectangle(X, Y, Width, Height, Color, StrokeThickness);
        }

        public override object Clone()
        {
            return MemberwiseClone();
        }
    }
}