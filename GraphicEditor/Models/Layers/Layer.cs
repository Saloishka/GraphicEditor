using GraphicEditor.Abstractions;
using GraphicEditor.Utilities;
using System.Collections.ObjectModel;
using System.Collections.Generic;

namespace GraphicEditor.Models
{
    public class Layer : ObservableObject
    {
        private string _name;
        private bool _isVisible = true;
        private bool _isLocked = false;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public bool IsVisible
        {
            get => _isVisible;
            set { _isVisible = value; OnPropertyChanged(); OnVisibilityChanged?.Invoke(); }
        }

        public bool IsLocked
        {
            get => _isLocked;
            set { _isLocked = value; OnPropertyChanged(); }
        }        
        public ObservableCollection<IShape> Shapes { get; } = new ObservableCollection<IShape>();
        
        public List<GraphicEditor.Services.ImageEffects.IImageEffect> Effects { get; } = new List<GraphicEditor.Services.ImageEffects.IImageEffect>();

        public event System.Action OnVisibilityChanged;
    }
}