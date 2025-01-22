using System.Drawing;
using System.Drawing.Imaging;
using QRCoder;

namespace Shift_System.Application.Extensions
{
    public static class QRCodeHelper
    {
        public static string GenerateQRCode(string content, string uploadFolderPath)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    using (Bitmap qrBitmap = qrCode.GetGraphic(20))
                    {
                        var uniqueFileName = $"{Guid.NewGuid()}.png";
                        var filePath = Path.Combine(uploadFolderPath, uniqueFileName);
                        qrBitmap.Save(filePath, ImageFormat.Png);
                        return uniqueFileName;
                    }
                }
            }
        }
    }
}
