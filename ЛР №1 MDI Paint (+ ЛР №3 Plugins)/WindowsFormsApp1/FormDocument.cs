using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FormDocument : Form
    {

        private int X, Y;
        private MainForm parentForm;
        private Graphics img;
        public bool localChanged;

        /// <summary>
        /// Основной битмап
        /// </summary>
        public Bitmap Image { get; set; }
        /// <summary>
        /// временный битмап
        /// </summary>
        private Bitmap tmp { get; set; }
        public static int starEnd { get; set; }

        // ЭЛЕМЕНТ ДЛЯ ВСТАВКИ ТЕКСТА
        private RichTextBox textBox;

        // ЗАКРАСКА ФИГУР
        public static bool isFilled = false; // По умолчанию не закрашены

        // ПЕРЕМЕННЫЕ ДЛЯ МАСШТАБИРОВАНИЯ
        private float scaleFactor = 1.0f; // Коэффициент масштабирования
        private const float scaleStep = 1.2f; // Шаг увеличения/уменьшения
        private const float minScale = 0.5f;  // Минимальный масштаб
        private const float maxScale = 5.0f;  // Максимальный масштаб


        public FormDocument(MainForm parentForm)
        {
            InitializeComponent();
            this.parentForm = parentForm;
            Image = new Bitmap(parentForm.WidthImage, parentForm.HeightImage);
            tmp = new Bitmap(Image.Width, Image.Height);
            img = Graphics.FromImage(Image);
            img.Clear(Color.White);
            localChanged = true;
            starEnd = 5;
            this.Text = "Image" + $"{parentForm.count}";

            switch (parentForm.CurrentTool)
            {
                case Tools.Pen:
                case Tools.Line:
                case Tools.Ellipse:
                case Tools.Cylinder:
                    this.Cursor = Cursors.Cross;
                    break;
                case Tools.Text:
                    this.Cursor = Cursors.IBeam;
                    break;
                default:
                    this.Cursor = Cursors.Default;
                    break;
            }

            textBox = new RichTextBox
            {
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false // Изначально скрыт
            };
            textBox.KeyDown += TextBox_KeyDown; // Обработчик клавиш
            this.Controls.Add(textBox);
        }

        public FormDocument(MainForm parentForm, string filename)
        {
            InitializeComponent();
            this.parentForm = parentForm;

            switch (parentForm.CurrentTool)
            {
                case Tools.Pen:
                case Tools.Line:
                case Tools.Ellipse:
                case Tools.Cylinder:
                    this.Cursor = Cursors.Cross;
                    break;
                case Tools.Text:
                    this.Cursor = Cursors.IBeam;
                    break;
                default:
                    this.Cursor = Cursors.Default;
                    break;
            }

            using (Stream s = new FileStream(filename, FileMode.Open, FileAccess.Read))
            {
                Image = new Bitmap(s);
            }
            tmp = new Bitmap(Image.Width, Image.Height);
            this.Text = filename;
            localChanged = false;
            starEnd = 5;
        }

        // ОПУСКАЕМ КУРСОР
        private void FormDocument_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Переводим координаты мыши в оригинальные координаты изображения
                X = (int)(e.X / scaleFactor);
                Y = (int)(e.Y / scaleFactor);

                // Переводим координаты с учетом масштаба
                int realX = (int)(e.X / scaleFactor);
                int realY = (int)(e.Y / scaleFactor);

                if (parentForm.CurrentTool == Tools.Fill)
                {
                    FillArea(realX, realY, MainForm.CurrentColor);
                    Invalidate(); // Перерисовываем холст
                }
                else if (parentForm.CurrentTool == Tools.Text)
                {
                    ShowTextBox(realX, realY); // Теперь передаются правильные координаты
                }
                else
                {
                    X = realX;
                    Y = realY;
                }
            }
        }

        // ДВИГАЕМ КУРСОРОМ
        private void FormDocument_MouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                // Переводим координаты мыши в "оригинальные" координаты изображения
                int realX = (int)(e.X / scaleFactor);
                int realY = (int)(e.Y / scaleFactor);

                if (e.Button == MouseButtons.Left)
                {
                    switch (parentForm.CurrentTool)
                    {
                        case Tools.Pen:
                            img = Graphics.FromImage(Image);
                            Pen pen = new Pen(MainForm.CurrentColor, MainForm.CurrentWidth / scaleFactor); // Масштабируем толщину
                            pen.StartCap = LineCap.Round;
                            pen.EndCap = LineCap.Round;
                            img.DrawLine(pen, X, Y, realX, realY);
                            X = realX;
                            Y = realY;
                            Invalidate();
                            parentForm.changed = true;
                            localChanged = true;
                            break;

                        case Tools.Eraser:
                            img = Graphics.FromImage(Image);
                            Pen eraser = new Pen(Color.White, MainForm.CurrentWidth / scaleFactor);
                            eraser.StartCap = LineCap.Round;
                            eraser.EndCap = LineCap.Round;
                            img.DrawLine(eraser, X, Y, realX, realY);
                            X = realX;
                            Y = realY;
                            Invalidate();
                            parentForm.changed = true;
                            localChanged = true;
                            break;
                        case Tools.Ellipse:
                            tmp = new Bitmap(Image.Width, Image.Height);
                            using (var g = Graphics.FromImage(tmp))
                            {
                                Pen shapePen = new Pen(MainForm.CurrentColor, MainForm.CurrentWidth / scaleFactor);
                                Brush shapeBrush = new SolidBrush(MainForm.CurrentColor);

                                int width = realX - X;
                                int height = realY - Y;

                                if (isFilled)
                                    g.FillEllipse(shapeBrush, X, Y, width, height);
                                else
                                    g.DrawEllipse(shapePen, X, Y, width, height);
                            }
                            Invalidate();
                            break;

                        case Tools.Line:
                            tmp = new Bitmap(Image.Width, Image.Height);
                            using (var g = Graphics.FromImage(tmp))
                            {
                                Pen shapePen = new Pen(MainForm.CurrentColor, MainForm.CurrentWidth / scaleFactor);

                                // Преобразуем координаты для корректного рисования фигур (учитываем масштаб)
                                realX = (int)(e.X / scaleFactor);
                                realY = (int)(e.Y / scaleFactor);

                                if (parentForm.CurrentTool == Tools.Line)
                                {
                                    g.DrawLine(shapePen, X, Y, realX, realY);
                                }
                                else if (parentForm.CurrentTool == Tools.Ellipse)
                                {
                                    g.DrawEllipse(shapePen, X, Y, realX - X, realY - Y);
                                }
                                else if (parentForm.CurrentTool == Tools.Cylinder)
                                {
                                    g.DrawEllipse(shapePen, X, Y, realX - X, (realY - Y) / 4);
                                    g.DrawEllipse(shapePen, X, realY - (realY - Y) / 4, realX - X, (realY - Y) / 4);
                                    g.DrawLine(shapePen, X, Y + (realY - Y) / 8, X, realY - (realY - Y) / 8);
                                    g.DrawLine(shapePen, realX, Y + (realY - Y) / 8, realX, realY - (realY - Y) / 8);
                                }
                            }
                            Invalidate();
                            break;
                        case Tools.Cylinder:
                            tmp = new Bitmap(Image.Width, Image.Height);
                            using (var g = Graphics.FromImage(tmp))
                            {
                                Pen shapePen = new Pen(MainForm.CurrentColor, MainForm.CurrentWidth / scaleFactor);
                                Brush shapeBrush = new SolidBrush(MainForm.CurrentColor);

                                int left = Math.Min(X, realX); // Левая граница
                                int top = Math.Min(Y, realY); // Верхняя граница
                                int width = Math.Abs(realX - X);
                                int height = Math.Abs(realY - Y);
                                int ellipseHeight = height / 4;

                                if (isFilled)
                                {
                                    // Закрашиваем верхний и нижний эллипсы
                                    g.FillEllipse(shapeBrush, left, top, width, ellipseHeight);
                                    g.FillRectangle(shapeBrush, left, top + ellipseHeight / 2, width, height - ellipseHeight);

                                    // Закрашиваем нижний эллипс
                                    g.FillEllipse(shapeBrush, left, top + height - ellipseHeight, width, ellipseHeight);
                                }
                                else
                                {
                                    // Верхний эллипс (полный)
                                    g.DrawEllipse(shapePen, left, top, width, ellipseHeight);

                                    // Боковые линии
                                    g.DrawLine(shapePen, left, top + ellipseHeight / 2, left, top + height - ellipseHeight / 2);
                                    g.DrawLine(shapePen, left + width, top + ellipseHeight / 2, left + width, top + height - ellipseHeight / 2);

                                    // Нижний эллипс (ТОЛЬКО передняя часть!)
                                    g.DrawArc(shapePen, left, top + height - ellipseHeight, width, ellipseHeight, 0, 180);
                                }
                            }
                            Invalidate();
                            break;
                    }
                }
                // Показываем корректные координаты в статусной строке
                parentForm.changeXY(realX, realY);
            }
            catch { }
        }

        // ПОДНИМАЕМ КУРСОР
        private void FormDocument_MouseUp(object sender, MouseEventArgs e)
        {
            if (parentForm.CurrentTool == Tools.Line || parentForm.CurrentTool == Tools.Ellipse || parentForm.CurrentTool == Tools.Cylinder)
            {
                img = Graphics.FromImage(Image);
                Pen shapePen = new Pen(MainForm.CurrentColor, MainForm.CurrentWidth / scaleFactor);

                // Преобразуем координаты
                int realX = (int)(e.X / scaleFactor);
                int realY = (int)(e.Y / scaleFactor);

                if (parentForm.CurrentTool == Tools.Line)
                {
                    img.DrawLine(shapePen, X, Y, realX, realY);
                }
                else if (parentForm.CurrentTool == Tools.Ellipse)
                {
                    img = Graphics.FromImage(Image);
                    shapePen = new Pen(MainForm.CurrentColor, MainForm.CurrentWidth / scaleFactor);
                    Brush shapeBrush = new SolidBrush(MainForm.CurrentColor);

                    int width = realX - X;
                    int height = realY - Y;

                    if (isFilled)
                        img.FillEllipse(shapeBrush, X, Y, width, height);
                    else
                        img.DrawEllipse(shapePen, X, Y, width, height);

                    tmp = new Bitmap(1, 1);
                    Invalidate();
                    parentForm.changed = true;
                    localChanged = true;
                }
                else if (parentForm.CurrentTool == Tools.Cylinder)
                {
                    img = Graphics.FromImage(Image);
                    shapePen = new Pen(MainForm.CurrentColor, MainForm.CurrentWidth / scaleFactor);
                    Brush shapeBrush = new SolidBrush(MainForm.CurrentColor);

                    int left = Math.Min(X, realX);
                    int top = Math.Min(Y, realY);
                    int width = Math.Abs(realX - X);
                    int height = Math.Abs(realY - Y);
                    int ellipseHeight = height / 4;

                    if (isFilled)
                    {
                        // Закрашиваем верхний и нижний эллипсы
                        img.FillEllipse(shapeBrush, left, top, width, ellipseHeight);
                        img.FillRectangle(shapeBrush, left, top + ellipseHeight / 2, width, height - ellipseHeight);
                        img.FillEllipse(shapeBrush, left, top + height - ellipseHeight, width, ellipseHeight);
                    }
                    else
                    {
                        // Верхний эллипс
                        img.DrawEllipse(shapePen, left, top, width, ellipseHeight);

                        // Боковые линии
                        img.DrawLine(shapePen, left, top + ellipseHeight / 2, left, top + height - ellipseHeight / 2);
                        img.DrawLine(shapePen, left + width, top + ellipseHeight / 2, left + width, top + height - ellipseHeight / 2);

                        // Нижний эллипс (ТОЛЬКО передняя дуга)
                        img.DrawArc(shapePen, left, top + height - ellipseHeight, width, ellipseHeight, 0, 180);
                    }

                    tmp = new Bitmap(1, 1);
                    Invalidate();
                    parentForm.changed = true;
                    localChanged = true;
                }

                tmp = new Bitmap(1, 1); // Очистка временного слоя
                Invalidate();
                parentForm.changed = true;
                localChanged = true;
            }
        }

        // КУРСОР ПОКИДАЕТ ОКНО
        private void FormDocument_MouseLeave(object sender, EventArgs e)
        {
            parentForm.changeXY(0, 0);
        }

        // ПЕРЕОПРЕДЕЛЯЕМ МЕТОД OnPaint
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            // Рисуем изображение в левом верхнем углу, но с масштабированием
            e.Graphics.DrawImage(Image, 0, 0, Image.Width * scaleFactor, Image.Height * scaleFactor);

            // Если рисуется фигура (линия, эллипс, цилиндр), рисуем её тоже с масштабированием
            if (parentForm.CurrentTool == Tools.Line || parentForm.CurrentTool == Tools.Ellipse || parentForm.CurrentTool == Tools.Cylinder)
            {
                e.Graphics.DrawImage(tmp, 0, 0, tmp.Width * scaleFactor, tmp.Height * scaleFactor);
            }
        }

        // ИЗМЕНЕНИЕ РАЗМЕРА ХОЛСТА
        public void changeSize()
        {
            try
            {
                Bitmap tmp = (Bitmap)Image.Clone();
                Image = new Bitmap(parentForm.WidthImage, parentForm.HeightImage);
                img = Graphics.FromImage(Image);
                img.Clear(Color.White);
                for (int Xcount = 0; Xcount < tmp.Width && Xcount < Image.Width; Xcount++)
                {
                    for (int Ycount = 0; Ycount < tmp.Height && Ycount < Image.Height; Ycount++)
                    {
                        Image.SetPixel(Xcount, Ycount, tmp.GetPixel(Xcount, Ycount));
                    }
                }
                Invalidate();
                parentForm.changed = true;
                localChanged = true;
            }
            catch { }
        }

        // ПРЕДЛОЖЕНИЕ СОХРАНИТЬ ПРИ ЗАКРЫТИИ ОКНА
        private void FormDocument_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (localChanged)
            {
                var r = MessageBox.Show($"Изображение {this.Text} было изменено. Сохранить?", "Сохранение изображения", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                switch (r)
                {
                    case DialogResult.Cancel:
                        e.Cancel = true;
                        break;
                    case DialogResult.Yes:
                        parentForm.сохранитьToolStripMenuItem_Click(sender, e);
                        break;
                }
            }
            if (parentForm.MdiChildren.Length == 1)
                parentForm.changed = false;
        }

        // МЕТОДЫ МАСШТАБИРОВАНИЯ

        public void ZoomIn()
        {
            if (scaleFactor < maxScale)
            {
                scaleFactor *= scaleStep;
                Invalidate(); // Перерисовываем холст
            }
        }

        public void ZoomOut()
        {
            if (scaleFactor > minScale)
            {
                scaleFactor /= scaleStep;
                Invalidate(); // Перерисовываем холст
            }
        }

        // ЗАЛИВКА
        private void FillArea(int x, int y, Color newColor)
        {
            Color oldColor = Image.GetPixel(x, y);
            if (oldColor.ToArgb() == newColor.ToArgb()) return; // Если цвет уже тот же, ничего не делаем

            Stack<Point> pixels = new Stack<Point>();
            pixels.Push(new Point(x, y));

            while (pixels.Count > 0)
            {
                Point p = pixels.Pop();

                if (p.X < 0 || p.X >= Image.Width || p.Y < 0 || p.Y >= Image.Height) continue;
                if (Image.GetPixel(p.X, p.Y) != oldColor) continue;

                Image.SetPixel(p.X, p.Y, newColor);

                pixels.Push(new Point(p.X - 1, p.Y));
                pixels.Push(new Point(p.X + 1, p.Y));
                pixels.Push(new Point(p.X, p.Y - 1));
                pixels.Push(new Point(p.X, p.Y + 1));
            }
        }

        // ВСТАВКА ТЕКСТА
        private void ShowTextBox(int x, int y)
        {
            // Конвертируем координаты для корректного позиционирования RichTextBox
            int scaledX = (int)(x / scaleFactor);
            int scaledY = (int)(y / scaleFactor);

            textBox.Location = new Point(scaledX, scaledY);
            textBox.Size = new Size((int)(200 / scaleFactor), (int)(30 / scaleFactor)); // Масштабируем размер
            textBox.Font = new Font("Arial", (int)(12 / scaleFactor)); // Масштабируем шрифт
            textBox.ForeColor = MainForm.CurrentColor;
            textBox.Text = "";
            textBox.Visible = true;
            textBox.Focus();
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                InsertTextToImage(textBox.Text, textBox.Location.X, textBox.Location.Y);
                textBox.Visible = false; // Скрываем поле после ввода
                e.SuppressKeyPress = true; // Убираем звуковой сигнал
            }
        }

        private void InsertTextToImage(string text, int x, int y)
        {
            // Преобразуем координаты обратно в масштабированное изображение
            int realX = (int)(x * scaleFactor);
            int realY = (int)(y * scaleFactor);

            using (Graphics g = Graphics.FromImage(Image))
            {
                using (Font font = new Font("Arial", (int)(12 * scaleFactor))) // Увеличиваем шрифт при увеличенном масштабе
                using (SolidBrush brush = new SolidBrush(MainForm.CurrentColor))
                {
                    g.DrawString(text, font, brush, realX, realY);
                }
            }
            Invalidate(); // Перерисовываем холст
        }
    }
}
