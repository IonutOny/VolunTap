using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VolunTap.Services
{
    public class ImageService
    {
        public async Task<byte[]> PickImageAsync()
        {
            var fileResult = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Selecteaza o imagine"
            });

            if (fileResult == null)
                return Array.Empty<byte>();

            var validExtensions = new[] { ".jpg", ".jpeg", ".png" };
            if (!validExtensions.Any(ext => fileResult.FileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException("Fisierul selectat nu este imagine valida.");

            using var stream = await fileResult.OpenReadAsync();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);

            return memoryStream.ToArray();
        }
    }

}
