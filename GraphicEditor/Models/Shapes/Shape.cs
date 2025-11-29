using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using GraphicEditor.Abstractions;

namespace GraphicEditor.Models.Shapes
{
    public abstract class Shape : IShape
    {
        public string Name { get; protected set; } = string.Empty;
        public double StrokeThickness { get; set; } = 1; 
        public string Color { get; set; } = "Black";
        public abstract void Draw(IRenderer renderer);

        public abstract object Clone();   
    }
}