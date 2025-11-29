using GraphicEditor.Abstractions;
using GraphicEditor.Models;
using GraphicEditor.Models.Shapes;
using GraphicEditor.Services.ImageIO;
using GraphicEditor.Services.ImageIO.Proxy;
using GraphicEditor.Utilities;
using System.Collections.ObjectModel;
using GraphicEditor.Services.Tools;
using System.Linq;
using System.Windows.Input;
using GraphicEditor.Services.UndoRedo;
using GraphicEditor.Commands;
using GraphicEditor.Services.ImageEffects;
using System.Collections.Generic;
using System.Windows.Media.Imaging;
using System.Threading;
using GraphicEditor.Views.Components;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GraphicEditor.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        public ObservableCollection<Layer> Layers { get; } = new();

        private Layer _activeLayer;
        private string _currentColor = "Black";
        public string CurrentColor
        {
            get => _currentColor;
            set
            {
                _currentColor = value;
                OnPropertyChanged();
                UpdateToolColor(value); 
            }
        }

        private double _currentThickness = 2;
        public double CurrentThickness
        {
            get => _currentThickness;
            set
            {
                _currentThickness = value;
                OnPropertyChanged();                
                if (CurrentTool is GraphicEditor.Services.Tools.FreehandTool ft)
                {
                    ft.UpdateThickness(value);
                }
                if (CurrentTool is CircleTool ct) ct.StrokeThickness = value;
                else if (CurrentTool is RectangleTool rt) rt.StrokeThickness = value;
                else if (CurrentTool is TriangleTool tt) tt.StrokeThickness = value;
            }
        }

        public Layer ActiveLayer
        {
            get => _activeLayer;
            set { _activeLayer = value; OnPropertyChanged(); CommandManager.InvalidateRequerySuggested(); }
        }

        private double _canvasWidth = 800;
        public double CanvasWidth
        {
            get => _canvasWidth;
            set { _canvasWidth = value; OnPropertyChanged(); }
        }

        private double _canvasHeight = 600;
        public double CanvasHeight
        {
            get => _canvasHeight;
            set { _canvasHeight = value; OnPropertyChanged(); }
        }

        public ITool CurrentTool { get; set; }

        private IRenderer _renderer;
        private IFileService _fileService;
        private ImageExporter _imageExporter;
        private readonly HistoryService _history = new HistoryService();

        private ImageEffectsService _effectsService = new ImageEffectsService();
        
        private bool _isGrayscaleEnabled;
        public bool IsGrayscaleEnabled
        {
            get => _isGrayscaleEnabled;
            set { _isGrayscaleEnabled = value; OnPropertyChanged(); UpdateEffectsPreview(); }
        }

        private bool _isInfraredEnabled;
        public bool IsInfraredEnabled
        {
            get => _isInfraredEnabled;
            set { _isInfraredEnabled = value; OnPropertyChanged(); UpdateEffectsPreview(); }
        }

        private double _infraredIntensity = 1.0;
        public double InfraredIntensity
        {
            get => _infraredIntensity;
            set { _infraredIntensity = value; OnPropertyChanged(); UpdateEffectsPreview(); }
        }

        private double _infraredGamma = 1.0;
        public double InfraredGamma
        {
            get => _infraredGamma;
            set { _infraredGamma = value; OnPropertyChanged(); UpdateEffectsPreview(); }
        }

        private double _infraredContrast = 1.0;
        public double InfraredContrast
        {
            get => _infraredContrast;
            set { _infraredContrast = value; OnPropertyChanged(); UpdateEffectsPreview(); }
        }

        
        public RelayCommand SelectToolCommand { get; private set; }
        public ICommand CreateNewCommand { get; }
        public ICommand OpenImageCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand AddLayerCommand { get; }
        public ICommand RemoveLayerCommand { get; }
        public ICommand ToggleLockCommand { get; }
        public ICommand UndoCommand { get; }
        public ICommand RedoCommand { get; }
        public ICommand SelectColorCommand { get; }

        public ICommand ApplyEffectsCommand { get; }
        public ICommand ClearEffectsCommand { get; }
        
        public ICommand ApplyGrayscaleToLayerCommand { get; }
        public ICommand ApplyInfraredToLayerCommand { get; }
        public ICommand ResetLayerEffectsCommand { get; }

        public MainViewModel()
        {
            _fileService = new FileServiceProxy();
            _imageExporter = new ImageExporter();

            CreateNewCommand = new RelayCommand(_ => CreateNewProject());
            OpenImageCommand = new RelayCommand(_ => OpenProject());
            SaveCommand = new RelayCommand(param => SaveProject(param));

            AddLayerCommand = new RelayCommand(_ => AddLayer());
            RemoveLayerCommand = new RelayCommand(_ => RemoveActiveLayer(), _ => Layers.Count > 1);
            ToggleLockCommand = new RelayCommand(obj =>
            {
                if (obj is Layer layer) layer.IsLocked = !layer.IsLocked;
            });

            UndoCommand = new RelayCommand(_ => { _history.Undo(); RefreshCanvas(); CommandManager.InvalidateRequerySuggested(); }, _ => _history.CanUndo);
            RedoCommand = new RelayCommand(_ => { _history.Redo(); RefreshCanvas(); CommandManager.InvalidateRequerySuggested(); }, _ => _history.CanRedo);


            SelectColorCommand = new RelayCommand(param =>
            {
                if (param is string colorCode)
                {
                    CurrentColor = colorCode;
                }
            });

            ApplyEffectsCommand = new RelayCommand(_ => UpdateEffectsPreview());
            ClearEffectsCommand = new RelayCommand(_ => {
                IsGrayscaleEnabled = false;
                IsInfraredEnabled = false;
                InfraredIntensity = 1.0;
                InfraredGamma = 1.0;
                InfraredContrast = 1.0;
                ClearEffects();
            });

            
            ApplyGrayscaleToLayerCommand = new RelayCommand(_ => ApplyEffectToActiveLayer(new GrayscaleEffect()));
            ApplyInfraredToLayerCommand = new RelayCommand(_ => {
                var ir = new InfraredEffect
                {
                    Intensity = InfraredIntensity,
                    Gamma = InfraredGamma,
                    Contrast = InfraredContrast
                };
                ApplyEffectToActiveLayer(ir);
            });
            ResetLayerEffectsCommand = new RelayCommand(_ => RemoveEffectsFromActiveLayer(), _ => ActiveLayer != null && ActiveLayer.Effects.Count > 0);

            
            SelectToolCommand = new RelayCommand(param =>
                {
                    string toolName = param as string;
                    switch (toolName)
                    {
                    case "Circle":
                        var ctool = new CircleTool { Color = CurrentColor, StrokeThickness = CurrentThickness };
                        CurrentTool = ctool;
                        break;
                    case "Rectangle":
                        var rtool = new RectangleTool { Color = CurrentColor, StrokeThickness = CurrentThickness };
                        CurrentTool = rtool;
                        break;
                    case "Triangle":
                        var ttool = new TriangleTool { Color = CurrentColor, StrokeThickness = CurrentThickness };
                        CurrentTool = ttool;
                        break;
                    case "Text":
                        CurrentTool = new TextTool();
                        break;
                    case "Pen":
                        CurrentThickness = 2;
                        CurrentTool = new FreehandTool("Pen", CurrentColor, CurrentThickness);
                        break;
                    case "Brush":
                        CurrentThickness = 10;
                        CurrentTool = new FreehandTool("Brush", CurrentColor, CurrentThickness);
                        break;                                      
                        case "Eraser":                            
                            CurrentThickness = 20;
                            CurrentTool = new GraphicEditor.Services.Tools.FreehandTool("Eraser", "White", CurrentThickness);
                            break;

                    }
                });

                
                CurrentTool = new CircleTool { StrokeThickness = CurrentThickness };
                
                CreateNewProject();
        }
        

        private void AddLayer()
        {
            var newLayer = new Layer { Name = $"Шар {Layers.Count + 1}" };
            newLayer.OnVisibilityChanged += () => RefreshCanvas();
            Layers.Add(newLayer);
            ActiveLayer = newLayer;
        }

        private void RemoveActiveLayer()
        {
            if (ActiveLayer != null && Layers.Count > 1)
            {
                var layerToRemove = ActiveLayer;
                Layers.Remove(layerToRemove);
                ActiveLayer = Layers.Last();
                RefreshCanvas();
            }
        }

        public void SetRenderer(IRenderer renderer)
        {
            _renderer = renderer;
            RefreshCanvas();
        }

        public void HandleMouseDown(double x, double y)
        {
            if (ActiveLayer == null || ActiveLayer.IsLocked || !ActiveLayer.IsVisible) return;

            int before = ActiveLayer.Shapes.Count;
            CurrentTool?.OnMouseDown(x, y, ActiveLayer.Shapes);
            int after = ActiveLayer.Shapes.Count;
            if (after > before)
            {
                var added = ActiveLayer.Shapes[after - 1];
                var addCmd = new AddShapeCommand(ActiveLayer.Shapes, added, after - 1);
                _history.AddCommand(addCmd);
                CommandManager.InvalidateRequerySuggested();
            }

            RefreshCanvas();
        }

        public void HandleMouseMove(double x, double y)
        {
            if (ActiveLayer == null || ActiveLayer.IsLocked || !ActiveLayer.IsVisible) return;
            CurrentTool?.OnMouseMove(x, y, ActiveLayer.Shapes);
            RefreshCanvas();
        }

        public void HandleMouseUp(double x, double y)
        {
            if (ActiveLayer == null || ActiveLayer.IsLocked || !ActiveLayer.IsVisible) return;

            int before = ActiveLayer.Shapes.Count;
            CurrentTool?.OnMouseUp(x, y, ActiveLayer.Shapes);
            int after = ActiveLayer.Shapes.Count;
            if (after > before)
            {
                var added = ActiveLayer.Shapes[after - 1];
                var addCmd = new AddShapeCommand(ActiveLayer.Shapes, added, after - 1);
                _history.AddCommand(addCmd);
                CommandManager.InvalidateRequerySuggested();
            }

            RefreshCanvas();
        }

        public void AddShapeWithHistory(IShape shape, int? index = null)
        {
            if (ActiveLayer == null) return;
            if (index.HasValue && index.Value >= 0 && index.Value <= ActiveLayer.Shapes.Count)
                ActiveLayer.Shapes.Insert(index.Value, shape);
            else
                ActiveLayer.Shapes.Add(shape);

            var cmd = new AddShapeCommand(ActiveLayer.Shapes, shape, index ?? (ActiveLayer.Shapes.Count - 1));
            _history.AddCommand(cmd);
            CommandManager.InvalidateRequerySuggested();
            RefreshCanvas();
        }

        private void CreateNewProject()
        {
            Layers.Clear();
            AddLayer();
            CanvasWidth = 800;
            CanvasHeight = 600;
            RefreshCanvas();
        }

        private void OpenProject()
        {
            var image = _fileService.OpenImage();
            if (image != null)
            {
                CreateNewProject();
                CanvasWidth = image.PixelWidth;
                CanvasHeight = image.PixelHeight;
                var imageShape = new ImageShape(image) { X = 0, Y = 0 };
                ActiveLayer.Shapes.Add(imageShape);
                RefreshCanvas();
            }
        }

        private void SaveProject(object visualElement)
        {
            if (visualElement is System.Windows.FrameworkElement element)
            {         
                ApplyCurrentEffectsToAllLayers();

                _fileService.SaveImage(element, _imageExporter);
            }
        }

        private void RefreshCanvas()
        {
            if (_renderer == null) return;
            _renderer.Clear();

            foreach (var layer in Layers)
            {
                if (!layer.IsVisible) continue;
             
                if (layer.Effects != null && layer.Effects.Count > 0)
                {

                    var tempCanvas = new Canvas
                    {
                        Width = CanvasWidth,
                        Height = CanvasHeight,
                        Background = Brushes.Transparent
                    };

                    var tempRenderer = new WpfRenderer(tempCanvas);

                    foreach (var shape in layer.Shapes)
                    {
                        shape.Draw(tempRenderer);
                    }

                    tempCanvas.Measure(new Size(CanvasWidth, CanvasHeight));
                    tempCanvas.Arrange(new Rect(0, 0, CanvasWidth, CanvasHeight));
                    tempCanvas.UpdateLayout();

                    var rtb = new RenderTargetBitmap((int)CanvasWidth, (int)CanvasHeight, 96d, 96d, PixelFormats.Pbgra32);
                    rtb.Render(tempCanvas);

                    
                    var result = _effectsService.ApplyEffects(rtb, layer.Effects);

                    
                    _renderer.DrawImage(result, 0, 0, CanvasWidth, CanvasHeight);
                }
                else
                {
                    
                    foreach (var shape in layer.Shapes)
                    {
                        shape.Draw(_renderer);
                    }
                }
            }
        }
        
        private void UpdateToolColor(string color)
        {
            if (CurrentTool is CircleTool ct) ct.Color = color;
            else if (CurrentTool is RectangleTool rt) rt.Color = color;
            else if (CurrentTool is TriangleTool tt) tt.Color = color;
            else if (CurrentTool is FreehandTool ft)
            {
                if (ft.Name != "Eraser")
                    ft.Color = color;
            }
        }

        private void UpdateEffectsPreview()
        {

            var effects = new List<IImageEffect>();
            if (IsGrayscaleEnabled) effects.Add(new GrayscaleEffect());
            if (IsInfraredEnabled)
            {
                var ir = new InfraredEffect
                {
                    Intensity = InfraredIntensity,
                    Gamma = InfraredGamma,
                    Contrast = InfraredContrast
                };
                effects.Add(ir);
            }

            ApplyEffectsToActiveImages(effects.Count > 0 ? effects : null);
        }

        private void ApplyEffectsToActiveImages(IEnumerable<IImageEffect> effects)
        {
            if (ActiveLayer == null) return;

            foreach (var img in ActiveLayer.Shapes.OfType<ImageShape>())
            {
                img.ApplyEffects(_effectsService, effects);
            }

            RefreshCanvas();
        }

        private void ClearEffects()
        {
            if (ActiveLayer == null) return;
            ActiveLayer.Effects.Clear();

            foreach (var img in ActiveLayer.Shapes.OfType<ImageShape>())
            {
                img.ApplyEffects(_effectsService, null);
            }
            RefreshCanvas();
        }

        private void ApplyEffectToActiveLayer(IImageEffect effect)
        {
            if (ActiveLayer == null || effect == null) return;

            ActiveLayer.Effects.Add(effect);

            foreach (var img in ActiveLayer.Shapes.OfType<ImageShape>())
            {
                img.ApplyEffects(_effectsService, null);
            }

            RefreshCanvas();

            CommandManager.InvalidateRequerySuggested();
        }

        private void RemoveEffectsFromActiveLayer()
        {
            if (ActiveLayer == null) return;

            ActiveLayer.Effects.Clear();

            foreach (var img in ActiveLayer.Shapes.OfType<ImageShape>())
            {
                img.ApplyEffects(_effectsService, null);
            }

            RefreshCanvas();

            CommandManager.InvalidateRequerySuggested();
        }

        public void ApplyCurrentEffectsToAllLayers()
        {
            var effects = new List<IImageEffect>();
            if (IsGrayscaleEnabled) effects.Add(new GrayscaleEffect());
            if (IsInfraredEnabled)
            {
                var ir = new InfraredEffect
                {
                    Intensity = InfraredIntensity,
                    Gamma = InfraredGamma,
                    Contrast = InfraredContrast
                };
                effects.Add(ir);
            }

            var useEffects = effects.Count > 0 ? effects : null;

            foreach (var layer in Layers)
            {
                foreach (var img in layer.Shapes.OfType<ImageShape>())
                {
                    img.ApplyEffects(_effectsService, useEffects);
                }
            }

            RefreshCanvas();
        }

    }
}   