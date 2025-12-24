using PluginInterface;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Threading.Tasks;

namespace FramePlugin
{
    [Version(1, 0)]
    public class FrameTransform : IPlugin
    {
        public string Name => "Художественная рамка";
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

                // подготовка
                if (token.IsCancellationRequested) return;
                progress?.Report(10);

                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // создание кисти
                    if (token.IsCancellationRequested) return;
                    var brush = new LinearGradientBrush(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        Color.Gold, Color.DarkRed, 45f);
                    progress?.Report(30);

                    // настройка пера
                    if (token.IsCancellationRequested)
                    {
                        brush.Dispose();
                        return;
                    }
                    var pen = new Pen(brush, 20); // Толщина рамки
                    pen.Alignment = PenAlignment.Inset;
                    progress?.Report(50);

                    // рисование рамки
                    if (token.IsCancellationRequested)
                    {
                        pen.Dispose();
                        brush.Dispose();
                        return;
                    }
                    graphics.DrawRectangle(pen, 0, 0, bitmap.Width - 1, bitmap.Height - 1);
                    progress?.Report(80);

                    // Завершение (100%)
                    pen.Dispose();
                    brush.Dispose();
                    progress?.Report(100);
                }
            }, token);
        }
    }
}