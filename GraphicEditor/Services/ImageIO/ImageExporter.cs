using GraphicEditor.Services.ImageIO.Formats;
using System.Windows.Media.Imaging;

namespace GraphicEditor.Services.ImageIO
{
    public class ImageExporter
    {
        private IImageFormat _format;

        public void SetFormat(IImageFormat format)
        {
            _format = format;
        }

        public void Export(BitmapSource source, string path)
        {
            if (_format == null)
            {
                _format = new PngFormat();
            }
            _format.Save(source, path);
        }
    }
}