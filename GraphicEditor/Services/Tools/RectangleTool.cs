using GraphicEditor.Abstractions;
using GraphicEditor.Models.Shapes;
using System;
using System.Collections.Generic;

namespace GraphicEditor.Services.Tools
{
    public class RectangleTool : ITool
    {
        public string Name => "Rectangle Tool";
        private RectangleShape _currentRect;
        private bool _isDrawing;
        private double _startX, _startY;
        public string Color { get; set; } = "Black";
        public double StrokeThickness { get; set; } = 1; 
        public void OnMouseDown(double x, double y, IList<IShape> shapes)
        {
            _isDrawing = true;
            _startX = x;
            _startY = y;

            _currentRect = new RectangleShape
            {
                X = x,
                Y = y,
                Width = 0,
                Height = 0,
                Color = this.Color,
                StrokeThickness = this.StrokeThickness 
            };
            shapes.Add(_currentRect);
        }

        public void OnMouseMove(double x, double y, IList<IShape> shapes)
        {
            if (!_isDrawing || _currentRect == null) return;
            
            _currentRect.X = Math.Min(_startX, x);
            _currentRect.Y = Math.Min(_startY, y);
            _currentRect.Width = Math.Abs(x - _startX);
            _currentRect.Height = Math.Abs(y - _startY);
        }

        public void OnMouseUp(double x, double y, IList<IShape> shapes)
        {
            _isDrawing = false;
            _currentRect = null;
        }
    }
}