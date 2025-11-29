using System.IO;
using System.Windows.Media.Imaging;

namespace GraphicEditor.Services.ImageIO.Formats
{
    public class PngFormat : IImageFormat
    {
        public void Save(BitmapSource source, string filePath)
        {
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                BitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(source));
                encoder.Save(fileStream);
            }
        }
    }
}