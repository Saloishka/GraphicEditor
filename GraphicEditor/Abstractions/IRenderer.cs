using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphicEditor.Abstractions
{
    public interface IRenderer
    {
        void Clear();
        void DrawCircle(double x, double y, double radius, string color, double thickness);
        void DrawRectangle(double x, double y, double width, double height, string color, double thickness);
        void DrawTriangle(double x, double y, double width, double height, string color, double thickness);
        void DrawText(double x, double y, string text, string color, double fontSize); 
        void DrawImage(System.Windows.Media.Imaging.BitmapSource image, double x, double y, double width, double height);
        void DrawPolyLine(System.Collections.Generic.List<System.Windows.Point> points, double thickness, string color, double opacity);
    }
}
