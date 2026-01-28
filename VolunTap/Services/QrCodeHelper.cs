using QRCoder;

namespace VolunTap.Helpers
{
    public static class QrCodeHelper
    {
        // Genereaza un QR code ca array de bytes PNG
        public static byte[] GenerateQrCode(string content)
        {
            var qrGenerator = new QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
            var pngQrCode = new PngByteQRCode(qrData);
            return pngQrCode.GetGraphic(20);
        }
    }
}
