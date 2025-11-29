using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media.Imaging;
using GraphicEditor.Services.ImageIO;

namespace GraphicEditor.Services.ImageIO.Proxy
{
    public class FileServiceProxy : IFileService
    {
        private RealFileService _realService;

        public BitmapSource OpenImage()
        {            
            if (_realService == null)
            {
                _realService = new RealFileService();
                Debug.WriteLine("FileServiceProxy: RealFileService initialized.");
            }

            Debug.WriteLine("FileServiceProxy: Requesting file open dialog...");

            var result = _realService.OpenImage();

            if (result != null)
            {
                Debug.WriteLine($"FileServiceProxy: Image loaded. Size: {result.PixelWidth}x{result.PixelHeight}");
            }
            else
            {
                Debug.WriteLine("FileServiceProxy: User cancelled or error.");
            }

            return result;
        }

        public void SaveImage(FrameworkElement element, ImageExporter exporter)
        {
            if (element == null) throw new ArgumentNullException(nameof(element));
            if (exporter == null) throw new ArgumentNullException(nameof(exporter));
            
            if (_realService == null)
            {
                _realService = new RealFileService();
                Debug.WriteLine("FileServiceProxy: RealFileService initialized.");
            }

            Debug.WriteLine("FileServiceProxy: Delegating SaveImage to RealFileService...");
            _realService.SaveImage(element, exporter);
        }
    }
}