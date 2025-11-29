using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GraphicEditor.Abstractions;

namespace GraphicEditor.Models.Shapes
{
    public class Circle : Shape
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Radius { get; set; }
        public string Color { get; set; } = "Black";

        public Circle()
        {
            Name = "Circle";
        }

        public override void Draw(IRenderer renderer)
        {
            renderer.DrawCircle(X, Y, Radius, Color, StrokeThickness);
        }

        public override object Clone()
        {
            return MemberwiseClone(); 
        }
    }
}
