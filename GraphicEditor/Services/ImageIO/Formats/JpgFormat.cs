using System.IO;
using System.Windows.Media.Imaging;

namespace GraphicEditor.Services.ImageIO.Formats
{
    public class JpgFormat : IImageFormat
    {
        public void Save(BitmapSource source, string filePath)
        {
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                BitmapEncoder encoder = new JpegBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(source));
                encoder.Save(fileStream);
            }
        }
    }
}