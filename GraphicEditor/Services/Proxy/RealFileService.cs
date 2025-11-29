using GraphicEditor.Services.ImageIO.Formats;
using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GraphicEditor.Services.ImageIO.Proxy
{
    public class RealFileService : IFileService
    {
        public BitmapSource OpenImage()
        {            
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpg)|*.png;*.jpg";
            if (openFileDialog.ShowDialog() == true)
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(openFileDialog.FileName);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                return bitmap;
            }
            return null;
        }

        public void SaveImage(FrameworkElement element, ImageExporter exporter)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PNG Image (*.png)|*.png|JPEG Image (*.jpg)|*.jpg";

            if (saveFileDialog.ShowDialog() == true)
            {                
                double width = element.ActualWidth;
                double height = element.ActualHeight;
             
                RenderTargetBitmap renderBitmap =
                    new RenderTargetBitmap((int)width, (int)height, 96d, 96d, PixelFormats.Pbgra32);

                renderBitmap.Render(element);
                
                string ext = System.IO.Path.GetExtension(saveFileDialog.FileName).ToLower();

                if (ext == ".jpg" || ext == ".jpeg")
                    exporter.SetFormat(new JpgFormat());
                else
                    exporter.SetFormat(new PngFormat());
                
                exporter.Export(renderBitmap, saveFileDialog.FileName);
            }
        }
    }
}