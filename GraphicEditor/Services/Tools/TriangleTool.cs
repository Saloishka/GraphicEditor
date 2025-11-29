using GraphicEditor.Abstractions;
using GraphicEditor.Models.Shapes;
using System;
using System.Collections.Generic;

namespace GraphicEditor.Services.Tools
{
    public class TriangleTool : ITool
    {
        public string Name => "Triangle Tool";
        private TriangleShape _currentShape;
        private bool _isDrawing;
        private double _startX, _startY;
        public string Color { get; set; } = "Black";
        public double StrokeThickness { get; set; } = 1; 
        public void OnMouseDown(double x, double y, IList<IShape> shapes)
        {
            _isDrawing = true;
            _startX = x;
            _startY = y;

            _currentShape = new TriangleShape
            {
                X = x,
                Y = y,
                Width = 0,
                Height = 0,
                Color = this.Color,
                StrokeThickness = this.StrokeThickness 
            };
            shapes.Add(_currentShape);
        }

        public void OnMouseMove(double x, double y, IList<IShape> shapes)
        {
            if (!_isDrawing || _currentShape == null) return;

            _currentShape.X = Math.Min(_startX, x);
            _currentShape.Y = Math.Min(_startY, y);
            _currentShape.Width = Math.Abs(x - _startX);
            _currentShape.Height = Math.Abs(y - _startY);
        }

        public void OnMouseUp(double x, double y, IList<IShape> shapes)
        {
            _isDrawing = false;
            _currentShape = null;
        }
    }
}