using GraphicEditor.Abstractions;
using System.Collections.Generic;
using System.Windows.Media.Imaging;
using GraphicEditor.Services.ImageEffects;

namespace GraphicEditor.Models.Shapes
{
    public class ImageShape : Shape
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public BitmapSource Source { get; set; } 
        public BitmapSource OriginalSource { get; private set; }

        public ImageShape(BitmapSource source)
        {
            Name = "Imported Image";
            OriginalSource = source;
            Source = source;
            Width = source.PixelWidth;
            Height = source.PixelHeight;
        }

        public override void Draw(IRenderer renderer)
        {
            renderer.DrawImage(Source, X, Y, Width, Height);
        }

        public override object Clone()
        {
            
            return MemberwiseClone();
        }

        
        public void ApplyEffects(ImageEffectsService effectsService, IEnumerable<IImageEffect> effects)
        {
            if (effectsService == null) return;
            if (effects == null)
            {
                Source = OriginalSource;
                return;
            }

            var result = effectsService.ApplyEffects(OriginalSource, effects);
            if (result != null)
            {
                Source = result;
            }
            else
            {
                Source = OriginalSource;
            }
        }
    }
}