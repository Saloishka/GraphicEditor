using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GraphicEditor.Services.ImageEffects
{
    public class InfraredEffect : IImageEffect
    {
        public string Name => "Infrared (False Color)";

        
        public double Intensity { get; set; } = 1.0; 
        public double Gamma { get; set; } = 1.0; 
        public double Contrast { get; set; } = 1.0; 

        public InfraredEffect()
        {
        }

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

                
                double l = (0.299 * r + 0.587 * g + 0.114 * b);

                
                double norm = (l / 255.0) * Intensity;
                norm = Math.Clamp(norm, 0.0, 1.0);

                
                if (Gamma != 1.0)
                    norm = Math.Pow(norm, 1.0 / Gamma);

                
                if (Contrast != 1.0)
                {
                    norm = ((norm - 0.5) * Contrast) + 0.5;
                    norm = Math.Clamp(norm, 0.0, 1.0);
                }

                byte outR, outG, outB;

                if (norm <= 0.2)
                {
                    double t = norm / 0.2;                     
                    outR = (byte) Lerp(0, 148, t);
                    outG = (byte) Lerp(0, 0, t);
                    outB = (byte) Lerp(0, 211, t);
                }
                else if (norm <= 0.4)
                {
                    double t = (norm - 0.2) / 0.2; 
                    outR = (byte) Lerp(148, 255, t);
                    outG = (byte) Lerp(0, 0, t);
                    outB = (byte) Lerp(211, 0, t);
                }
                else if (norm <= 0.7)
                {
                    double t = (norm - 0.4) / 0.3; 
                    outR = (byte) Lerp(255, 255, t);
                    outG = (byte) Lerp(0, 255, t);
                    outB = (byte) Lerp(0, 0, t);
                }
                else
                {
                    double t = (norm - 0.7) / 0.3;                     
                    outR = (byte) Lerp(255, 255, t);
                    outG = (byte) Lerp(255, 255, t);
                    outB = (byte) Lerp(0, 255, t);
                }

                pixels[i + 0] = outB;
                pixels[i + 1] = outG;
                pixels[i + 2] = outR;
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

        private double Lerp(double a, double b, double t) => a + (b - a) * t;
    }
}
