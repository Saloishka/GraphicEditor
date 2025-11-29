using GraphicEditor.Models.Shapes;
using GraphicEditor.Services.Tools;
using GraphicEditor.ViewModels;
using GraphicEditor.Views.Components;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace GraphicEditor
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;
        private WpfRenderer _renderer;

        private TextBox _activeTextBox = null;

        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            Loaded += (s, e) =>
            {
                _renderer = new WpfRenderer(MainCanvas);
                _viewModel.SetRenderer(_renderer);

                TempCanvas.IsHitTestVisible = false;
            };
        }

        private void Window_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_activeTextBox == null) return;

            var clicked = e.OriginalSource as DependencyObject;
            if (IsDescendantOf(clicked, _activeTextBox)) return;

            MainCanvas.Focus();
        }

        private bool IsDescendantOf(DependencyObject descendant, DependencyObject ancestor)
        {
            while (descendant != null)
            {
                if (descendant == ancestor) return true;
                descendant = VisualTreeHelper.GetParent(descendant);
            }
            return false;
        }

        private void MainCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var pos = e.GetPosition(MainCanvas);

            if (_activeTextBox != null)
            {
                MainCanvas.Focus();
                e.Handled = true;
                return;
            }
            
            if (_viewModel.CurrentTool is TextTool && e.LeftButton == MouseButtonState.Pressed)
            {
                if (_viewModel.ActiveLayer == null || _viewModel.ActiveLayer.IsLocked || !_viewModel.ActiveLayer.IsVisible)
                    return;

                CreateInlineTextBox(pos.X, pos.Y);


                e.Handled = true;
                return;
            }

            _viewModel.HandleMouseDown(pos.X, pos.Y);
        }

        private void MainCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_activeTextBox != null) return;

            if (e.LeftButton == MouseButtonState.Pressed)
            {
                var pos = e.GetPosition(MainCanvas);
                _viewModel.HandleMouseMove(pos.X, pos.Y);
            }
        }

        private void MainCanvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (_viewModel.CurrentTool is TextTool) return;

            var pos = e.GetPosition(MainCanvas);
            _viewModel.HandleMouseUp(pos.X, pos.Y);
        }
        
        private void CreateInlineTextBox(double x, double y)
        {
            if (_activeTextBox != null)
            {
                CommitTextBox(_activeTextBox);
            }
            var tb = new TextBox
            {
                Width = 150,
                Height = 30,
                BorderBrush = Brushes.Blue,
                BorderThickness = new Thickness(1),
                Background = Brushes.Transparent,
                Foreground = Brushes.Black,
                Text = "",
                AcceptsReturn = true,
                IsHitTestVisible = true
            };

            Canvas.SetLeft(tb, x);
            Canvas.SetTop(tb, y);
            
            TempCanvas.IsHitTestVisible = true;
            TempCanvas.Children.Add(tb);

            _activeTextBox = tb;

            tb.Loaded += (s, e) =>
            {
                tb.Focus();
                tb.SelectAll();
            };

            tb.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    MainCanvas.Focus();
                    e.Handled = true;
                }                
                else if (e.Key == Key.Escape)
                {
                    TempCanvas.Children.Remove(tb);
                    _activeTextBox = null;
                    TempCanvas.IsHitTestVisible = false;
                    MainCanvas.Focus();
                }
            };

            
            tb.LostFocus += (s, e) =>
            {
            
                if (TempCanvas.Children.Contains(tb))
                {
                    CommitTextBox(tb);
                }
            
                TempCanvas.IsHitTestVisible = false;
            };
        }

        
        private void CommitTextBox(TextBox tb)
        {
            if (!string.IsNullOrWhiteSpace(tb.Text))
            {
        
                double x = Canvas.GetLeft(tb);
                double y = Canvas.GetTop(tb);

        
                var textShape = new TextShape
                {
                    X = x,
                    Y = y,
                    Text = tb.Text,
                    Color = _viewModel.CurrentColor, 
                    FontSize = 14
                };

                
                _viewModel.AddShapeWithHistory(textShape);

                
            }

            
            if (TempCanvas.Children.Contains(tb))
                TempCanvas.Children.Remove(tb);

            _activeTextBox = null;

            
            TempCanvas.IsHitTestVisible = false;
        }
    }
}   