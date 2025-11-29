using GraphicEditor.Abstractions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace GraphicEditor.Views.Components
{
    public class WpfRenderer : IRenderer
    {
        private Canvas _canvas;

        public WpfRenderer(Canvas canvas)
        {
            _canvas = canvas;
        }

        public void Clear()
        {
            _canvas.Children.Clear();
        }

        public void DrawCircle(double x, double y, double radius, string color, double thickness)
        {
            var ellipse = new System.Windows.Shapes.Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Stroke = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color)),
                StrokeThickness = thickness 
            };

            System.Windows.Controls.Canvas.SetLeft(ellipse, x - radius);
            System.Windows.Controls.Canvas.SetTop(ellipse, y - radius);

            _canvas.Children.Add(ellipse);
        }

        public void DrawTriangle(double x, double y, double width, double height, string color, double thickness)
        {
            var polygon = new System.Windows.Shapes.Polygon
            {
                Stroke = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color)),
                StrokeThickness = thickness,
                Fill = System.Windows.Media.Brushes.Transparent 
            };

            
            polygon.Points.Add(new System.Windows.Point(width / 2, 0));
            polygon.Points.Add(new System.Windows.Point(0, height));
            polygon.Points.Add(new System.Windows.Point(width, height));

            System.Windows.Controls.Canvas.SetLeft(polygon, x);
            System.Windows.Controls.Canvas.SetTop(polygon, y);

            _canvas.Children.Add(polygon);
        }

        public void DrawText(double x, double y, string text, string color, double fontSize)
        {
            var tb = new System.Windows.Controls.TextBlock
            {
                Text = text,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color)),
                FontSize = fontSize 
            };

            System.Windows.Controls.Canvas.SetLeft(tb, x);
            System.Windows.Controls.Canvas.SetTop(tb, y);

            _canvas.Children.Add(tb);
        }
        public void DrawImage(System.Windows.Media.Imaging.BitmapSource image, double x, double y, double width, double height)
        {
            var imgControl = new System.Windows.Controls.Image
            {
                Source = image,
                Width = width,
                Height = height
            };

            Canvas.SetLeft(imgControl, x);
            Canvas.SetTop(imgControl, y);

            _canvas.Children.Add(imgControl);
        }

        public void DrawRectangle(double x, double y, double width, double height, string color, double thickness)
        {
            var rect = new System.Windows.Shapes.Rectangle
            {
                Width = width,
                Height = height,
                Stroke = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color)),
                StrokeThickness = thickness
            };

            System.Windows.Controls.Canvas.SetLeft(rect, x);
            System.Windows.Controls.Canvas.SetTop(rect, y);

            _canvas.Children.Add(rect);
        }


        public void DrawPolyLine(List<System.Windows.Point> points, double thickness, string color, double opacity)
        {
            if (points == null || points.Count < 2) return;

            var polyline = new System.Windows.Shapes.Polyline
            {
                Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)),
                StrokeThickness = thickness,
                StrokeLineJoin = PenLineJoin.Round,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                Opacity = opacity
            };

            foreach (var p in points)
            {
                polyline.Points.Add(p);
            }

            _canvas.Children.Add(polyline);
        }


    }
}
