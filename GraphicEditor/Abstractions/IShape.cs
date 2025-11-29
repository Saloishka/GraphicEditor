using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphicEditor.Abstractions
{
    public interface IShape : global::System.ICloneable
    {
        string Name { get; }
        double StrokeThickness { get; set; }
        string Color { get; set; }
        void Draw(IRenderer renderer); 
    }
}
