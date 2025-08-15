using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using ZXing;
using ZXing.Common;
using ZXing.Rendering;               // BitmapRenderer için
using ZXing.Windows.Compatibility;   // Windows/Bitmap uyumluluğu

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1 - Barkod oluştur");
            Console.WriteLine("2 - Barkod oku");
            Console.WriteLine("3 - Çıkış");
            Console.Write("Seçiminiz: ");
            var secim = Console.ReadLine();

            if (secim == "1")
            {
                Console.Write("Barkod içeriğini giriniz: ");
                var icerik = Console.ReadLine() ?? "";

                Console.Write("Kaydedilecek dosya yolu (örn: C:\\Users\\ASUS\\Desktop\\barcode.png): ");
                var dosyaYolu = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(dosyaYolu))
                {
                    Console.WriteLine("❌ Geçersiz dosya yolu.");
                    continue;
                }

                var writer = new BarcodeWriter   // non-generic, Bitmap ile çalışır
                {
                    Format = BarcodeFormat.CODE_128,
                    Options = new EncodingOptions { Width = 300, Height = 100, Margin = 0 },
                    Renderer = new BitmapRenderer()
                };

                using (var bmp = writer.Write(icerik))
                {
                    bmp.Save(dosyaYolu, ImageFormat.Png);
                }

                Console.WriteLine($"✅ Barkod oluşturuldu: {dosyaYolu}");
            }
            else if (secim == "2")
            {
                Console.Write("Okunacak barkod dosya yolu: ");
                var dosyaYolu = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
                {
                    Console.WriteLine("❌ Dosya bulunamadı veya yol geçersiz.");
                    continue;
                }

               IBarcodeReader reader = new BarcodeReader();

                using (var bmp = (Bitmap)Image.FromFile(dosyaYolu))
                {
                    var result = reader.Decode(bmp);
                    if (result != null)
                        Console.WriteLine($"📌 Barkod içeriği: {result.Text}");
                    else
                        Console.WriteLine("❌ Barkod okunamadı.");
                }
            }
            else if (secim == "3")
            {
                break;
            }
            else
            {
                Console.WriteLine("Geçersiz seçim!");
            }
        }
    }
}
