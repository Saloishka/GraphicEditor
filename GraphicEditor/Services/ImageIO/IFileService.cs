using System.Windows;
using System.Windows.Media.Imaging;

namespace GraphicEditor.Services.ImageIO
{
    public interface IFileService
    {
        BitmapSource OpenImage();
        void SaveImage(FrameworkElement element, ImageExporter exporter);
    }
}