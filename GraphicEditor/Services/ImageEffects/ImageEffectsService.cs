using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace GraphicEditor.Services.ImageEffects
{
    public class ImageEffectsService
    {
        public async Task<BitmapSource> ApplyEffectsAsync(BitmapSource source, IEnumerable<IImageEffect> effects, CancellationToken ct = default)
        {
            if (source == null) return null;
            var current = source;
            if (effects == null) return current;

            foreach (var effect in effects)
            {
                ct.ThrowIfCancellationRequested();
                current = await effect.ApplyAsync(current, ct).ConfigureAwait(false);
            }

            return current;
        }

        public BitmapSource ApplyEffects(BitmapSource source, IEnumerable<IImageEffect> effects)
        {
            if (source == null) return null;
            var current = source;
            if (effects == null) return current;

            foreach (var effect in effects)
            {
                current = effect.Apply(current);
            }

            return current;
        }
    }
}
