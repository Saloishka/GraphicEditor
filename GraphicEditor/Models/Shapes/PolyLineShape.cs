using GraphicEditor.Abstractions;
using System.Collections.Generic;
using System.Windows;
using System.Linq;

namespace GraphicEditor.Models.Shapes
{
    public class PolyLineShape : Shape
    {        
        public List<Point> Points { get; set; } = new List<Point>();
        public double StrokeThickness { get; set; } = 1;
        public string Color { get; set; } = "Black";
        public double Opacity { get; set; } = 1.0; 

        public PolyLineShape()
        {
            Name = "PolyLine";
        }

        public override void Draw(IRenderer renderer)
        {
            
            renderer.DrawPolyLine(Points, StrokeThickness, Color, Opacity);
        }

        public override object Clone()
        {
            var clone = (PolyLineShape)MemberwiseClone();
            clone.Points = new List<Point>(this.Points); 
            return clone;
        }
    }
}