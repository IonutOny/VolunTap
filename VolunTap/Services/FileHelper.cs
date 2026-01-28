using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace VolunTap.Helpers
{
    public static class FileHelper
    {
        public static async Task<string> SavePdfAsync(byte[] pdfData, string filename)
        {
            // Folderul public de Download
            var downloads = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            // Numele complet
            var filePath = Path.Combine(downloads, filename);

            await File.WriteAllBytesAsync(filePath, pdfData);

            return filePath;
        }
    }
}
