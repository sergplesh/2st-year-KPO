using PluginInterface;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace NegativePlugin
{
    [Version(1, 0)]
    public class NegativeTransform : IPlugin
    {
        public string Name => "Негатив изображения";
        public string Author => "Плешка Сергей";

        public async Task TransformAsync(Bitmap bitmap, IProgress<int> progress, CancellationToken token)
        {
            await Task.Run(() =>
            {
                // Имитация длительной операции - задержка 3 секунды
                for (int i = 0; i < 30; i++) // 30 шагов по 100мс = 3 секунды
                {
                    if (token.IsCancellationRequested)
                        return;

                    Thread.Sleep(100); // 100мс задержка
                    progress?.Report(i * 3); // Прогресс от 0 до 90%
                }

                // Блокируем битмап для быстрого доступа
                var bitmapData = bitmap.LockBits(
                    new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                    System.Drawing.Imaging.ImageLockMode.ReadWrite,
                    bitmap.PixelFormat);

                int bytesPerPixel = Image.GetPixelFormatSize(bitmap.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * bitmap.Height;
                byte[] pixels = new byte[byteCount];
                IntPtr ptrFirstPixel = bitmapData.Scan0;
                System.Runtime.InteropServices.Marshal.Copy(ptrFirstPixel, pixels, 0, pixels.Length);

                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;

                Parallel.For(0, heightInPixels, (y, state) =>
                {
                    if (token.IsCancellationRequested)
                        state.Stop();

                    int currentLine = y * bitmapData.Stride;
                    for (int x = 0; x < widthInBytes; x += bytesPerPixel)
                    {
                        for (int i = 0; i < 3; i++) // RGB компоненты
                        {
                            pixels[currentLine + x + i] = (byte)(255 - pixels[currentLine + x + i]);
                        }
                    }

                    // Отчет о прогрессе каждые 10 строк
                    if (y % 10 == 0)
                    {
                        int percentComplete = (int)((double)y / heightInPixels * 100);
                        progress?.Report(percentComplete);
                    }
                });

                if (!token.IsCancellationRequested)
                {
                    System.Runtime.InteropServices.Marshal.Copy(pixels, 0, ptrFirstPixel, pixels.Length);
                    progress?.Report(100);
                }

                bitmap.UnlockBits(bitmapData);
            }, token);
        }
    }
}