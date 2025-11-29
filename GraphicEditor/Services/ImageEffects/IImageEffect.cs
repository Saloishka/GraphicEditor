using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace GraphicEditor.Services.ImageEffects
{
    public interface IImageEffect
    {
        string Name { get; }


        BitmapSource Apply(BitmapSource input);


        Task<BitmapSource> ApplyAsync(BitmapSource input, CancellationToken ct = default);
    }
}
