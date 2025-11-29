using GraphicEditor.Abstractions;
using GraphicEditor.Models.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GraphicEditor.Services.Tools
{
    public class CircleTool : ITool
    {
        public string Name => "Circle Tool";
        private Circle _currentCircle;
        private bool _isDrawing;
        private double _startX, _startY;
        public string Color { get; set; } = "Black";
        public double StrokeThickness { get; set; } = 1;
        public void OnMouseDown(double x, double y, IList<IShape> shapes)
        {
            _isDrawing = true;
            _startX = x;
            _startY = y;

            _currentCircle = new Circle
            {
                X = x,
                Y = y,
                Radius = 0,              
                Color = this.Color,
                StrokeThickness = this.StrokeThickness              
            };
            shapes.Add(_currentCircle);
        }

        public void OnMouseMove(double x, double y, IList<IShape> shapes)
        {
            if (!_isDrawing || _currentCircle == null) return;

            double distance = Math.Sqrt(Math.Pow(x - _startX, 2) + Math.Pow(y - _startY, 2));
            _currentCircle.Radius = distance;
        }

        public void OnMouseUp(double x, double y, IList<IShape> shapes)
        {
            _isDrawing = false;
            _currentCircle = null;
        }
    }
}