using System.Drawing;
using System.Drawing.Imaging;

namespace Shift_System.Shared.Helpers
{
    public static class BarcodeHelper
    {
        /// <summary>
        /// EAN-13 formatında rastgele barkod numarası üretir.
        /// </summary>
        /// <returns>EAN-13 formatında barkod numarası</returns>
        public static string GenerateEAN13Barcode()
        {
            Random random = new Random();
            string barcodePrefix = "869"; // Türkiye için EAN-13 başı
            string randomNumbers = new string(Enumerable.Range(0, 9).Select(_ => (char)('0' + random.Next(0, 10))).ToArray());
            string partialBarcode = barcodePrefix + randomNumbers;

            int checkDigit = CalculateEAN13CheckDigit(partialBarcode);
            return partialBarcode + checkDigit;
        }

        /// <summary>
        /// EAN-13 kontrol basamağını hesaplar.
        /// </summary>
        /// <param name="barcode">İlk 12 hanesi tamamlanmış barkod</param>
        /// <returns>Kontrol basamağı</returns>
        public static int CalculateEAN13CheckDigit(string barcode)
        {
            if (barcode.Length != 12 || !barcode.All(char.IsDigit))
            {
                throw new ArgumentException("Kontrol basamağı hesaplanacak barkod 12 haneli olmalıdır.");
            }

            int sum = 0;
            for (int i = 0; i < barcode.Length; i++)
            {
                int digit = int.Parse(barcode[i].ToString());
                sum += (i % 2 == 0) ? digit : digit * 3;
            }

            int checkDigit = (10 - (sum % 10)) % 10;
            return checkDigit;
        }

        /// <summary>
        /// EAN-13 barkod çizerek belirtilen dizine kaydeder.
        /// </summary>
        /// <param name="barcodeValue">EAN-13 formatındaki barkod değeri</param>
        /// <param name="saveDirectory">Barkodun kaydedileceği dizin</param>
        /// <returns>Barkod resminin dosya adı</returns>
        public static string GenerateBarcode(string barcodeValue, string saveDirectory)
        {
            if (barcodeValue.Length != 13 || !barcodeValue.All(char.IsDigit))
            {
                throw new ArgumentException("Barkod değeri EAN-13 formatında 13 haneli bir sayı olmalıdır.");
            }

            int width = 300;
            int height = 150;
            int barWidth = width / barcodeValue.Length;

            using (Bitmap bitmap = new Bitmap(width, height))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (Font font = new Font("Arial", 12, FontStyle.Bold))
            {
                graphics.Clear(Color.White);

                int x = 10;
                int y = 20;
                int barHeight = 100;

                for (int i = 0; i < barcodeValue.Length; i++)
                {
                    int digit = int.Parse(barcodeValue[i].ToString());
                    int barThickness = (digit % 2 == 0) ? 2 : 4;

                    if (digit % 2 == 0)
                    {
                        graphics.FillRectangle(Brushes.Black, x, y, barThickness, barHeight);
                    }
                    x += barThickness + 2;
                }

                // Barkodun altına numarayı ekle
                graphics.DrawString(barcodeValue, font, Brushes.Black, new PointF(30, 130));

                Directory.CreateDirectory(saveDirectory);
                string fileName = $"{Guid.NewGuid()}_barcode.png";
                string filePath = Path.Combine(saveDirectory, fileName);

                bitmap.Save(filePath, ImageFormat.Png);

                return fileName;
            }
        }
    }
}
