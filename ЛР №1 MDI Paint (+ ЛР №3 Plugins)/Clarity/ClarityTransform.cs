using PluginInterface;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace SharpnessPlugin
{
    [Version(1, 0)]
    public class ClarityTransform : IPlugin
    {
        public string Name => "Улучшение чёткости";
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

                float[,] kernel = {
                    { -1, -1, -1 },
                    { -1,  9, -1 },
                    { -1, -1, -1 }
                };

                Bitmap clone = (Bitmap)bitmap.Clone();
                int width = bitmap.Width;
                int height = bitmap.Height;

                var bitmapData = bitmap.LockBits(
                    new Rectangle(0, 0, width, height),
                    System.Drawing.Imaging.ImageLockMode.ReadWrite,
                    bitmap.PixelFormat);

                var cloneData = clone.LockBits(
                    new Rectangle(0, 0, width, height),
                    System.Drawing.Imaging.ImageLockMode.ReadOnly,
                    clone.PixelFormat);

                int bytesPerPixel = Image.GetPixelFormatSize(bitmap.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * height;
                byte[] pixels = new byte[byteCount];
                byte[] clonePixels = new byte[byteCount];

                System.Runtime.InteropServices.Marshal.Copy(bitmapData.Scan0, pixels, 0, pixels.Length);
                System.Runtime.InteropServices.Marshal.Copy(cloneData.Scan0, clonePixels, 0, clonePixels.Length);

                clone.UnlockBits(cloneData);

                Parallel.For(1, height - 1, (y, state) =>
                {
                    if (token.IsCancellationRequested)
                        state.Stop();

                    for (int x = 1; x < width - 1; x++)
                    {
                        float r = 0, g = 0, b = 0;

                        for (int ky = -1; ky <= 1; ky++)
                        {
                            for (int kx = -1; kx <= 1; kx++)
                            {
                                int offset = ((y + ky) * bitmapData.Stride) + ((x + kx) * bytesPerPixel);
                                float weight = kernel[ky + 1, kx + 1];

                                b += clonePixels[offset] * weight;
                                g += clonePixels[offset + 1] * weight;
                                r += clonePixels[offset + 2] * weight;
                            }
                        }

                        int currentOffset = (y * bitmapData.Stride) + (x * bytesPerPixel);
                        pixels[currentOffset] = Clamp((int)b);
                        pixels[currentOffset + 1] = Clamp((int)g);
                        pixels[currentOffset + 2] = Clamp((int)r);
                    }

                    if (y % 10 == 0)
                    {
                        int percentComplete = (int)((double)y / (height - 2) * 100);
                        progress?.Report(percentComplete);
                    }
                });

                if (!token.IsCancellationRequested)
                {
                    System.Runtime.InteropServices.Marshal.Copy(pixels, 0, bitmapData.Scan0, pixels.Length);
                    progress?.Report(100);
                }

                bitmap.UnlockBits(bitmapData);
            }, token);
        }

        private byte Clamp(int value)
        {
            return (byte)Math.Max(0, Math.Min(255, value));
        }
    }
}