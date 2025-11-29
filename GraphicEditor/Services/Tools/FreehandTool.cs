using GraphicEditor.Abstractions;
using GraphicEditor.Models.Shapes;
using System.Collections.Generic;
using System.Windows;

namespace GraphicEditor.Services.Tools
{
    public class FreehandTool : ITool
    {
        public string Name { get; private set; }
        public string Color { get; set; }
        private double _thickness;

        private PolyLineShape _currentShape;
        private bool _isDrawing;

        public FreehandTool(string name, string color, double thickness)
        {
            Name = name;
            Color = color;
            _thickness = thickness;
        }
        
        public void UpdateThickness(double thickness)
        {
            _thickness = thickness;
        }

        public void OnMouseDown(double x, double y, IList<IShape> shapes)
        {
            _isDrawing = true;
            _currentShape = new PolyLineShape
            {
                Color = this.Color, 
                StrokeThickness = _thickness,
                Opacity = Name == "Brush" ? 0.5 : 1.0 
            };
            _currentShape.Points.Add(new Point(x, y));
            shapes.Add(_currentShape);
        }

        public void OnMouseMove(double x, double y, IList<IShape> shapes)
        {
            if (!_isDrawing || _currentShape == null) return;

            _currentShape.Points.Add(new Point(x, y));
        }

        public void OnMouseUp(double x, double y, IList<IShape> shapes)
        {
            _isDrawing = false;
            _currentShape = null;
        }
    }
}