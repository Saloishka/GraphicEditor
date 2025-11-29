using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GraphicEditor.Services.ImageEffects
{
    public class GrayscaleEffect : IImageEffect
    {
        public string Name => "Grayscale";

        public BitmapSource Apply(BitmapSource input)
        {
            if (input == null) return null;            
            var formatted = new FormatConvertedBitmap(input, PixelFormats.Bgra32, null, 0);
            int width = formatted.PixelWidth;
            int height = formatted.PixelHeight;
            int stride = width * 4;
            byte[] pixels = new byte[height * stride];
            formatted.CopyPixels(pixels, stride, 0);

            for (int i = 0; i < pixels.Length; i += 4)
            {
                byte b = pixels[i + 0];
                byte g = pixels[i + 1];
                byte r = pixels[i + 2];
                byte a = pixels[i + 3];

                double l = 0.114 * b + 0.587 * g + 0.299 * r;
                byte lum = (byte) Math.Clamp((int) Math.Round(l), 0, 255);

                pixels[i + 0] = lum;
                pixels[i + 1] = lum;
                pixels[i + 2] = lum;
                pixels[i + 3] = a;
            }

            var wb = new WriteableBitmap(width, height, formatted.DpiX, formatted.DpiY, PixelFormats.Bgra32, null);
            wb.WritePixels(new System.Windows.Int32Rect(0, 0, width, height), pixels, stride, 0);
            wb.Freeze();
            return wb;
        }

        public Task<BitmapSource> ApplyAsync(BitmapSource input, CancellationToken ct = default)
        {
            return Task.Run(() => Apply(input), ct);
        }
    }
}
