using System.Windows.Media.Imaging;

namespace GraphicEditor.Services.ImageIO.Formats
{
    public interface IImageFormat
    {
        void Save(BitmapSource source, string filePath);
    }
}