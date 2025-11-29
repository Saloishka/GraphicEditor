using GraphicEditor.Abstractions;
using System;

namespace GraphicEditor.Models.Shapes
{
    public class TextShape : Shape
    {
        public double X { get; set; }
        public double Y { get; set; }
        public string Text { get; set; } = string.Empty;
        public string Color { get; set; } = "Black";
        public double FontSize { get; set; } = 16;

        public TextShape()
        {
            Name = "Text";
        }

        public override void Draw(IRenderer renderer)
        {            
            renderer.DrawText(X, Y, Text, Color, FontSize);
        }

        public override object Clone()
        {
            return MemberwiseClone();
        }
    }
}
