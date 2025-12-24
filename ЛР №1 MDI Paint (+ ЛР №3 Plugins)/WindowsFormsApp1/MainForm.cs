using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;
using PluginInterface;
using System.IO;
using Newtonsoft.Json;
using System.Threading;

namespace WindowsFormsApp1
{
    public partial class MainForm : Form
    {
        private async void ApplyPlugin(IPlugin plugin)
        {
            if (ActiveMdiChild is FormDocument doc)
            {
                using (var progressForm = new ProgressForm(plugin.Name))
                {
                    var cts = new CancellationTokenSource();
                    progressForm.CancelRequested += () => cts.Cancel();

                    try
                    {
                        // Показываем форму прогресса
                        progressForm.Show();

                        // Создаем копию изображения для обработки
                        Bitmap imageCopy = new Bitmap(doc.Image);

                        // Запускаем обработку
                        await plugin.TransformAsync(
                            imageCopy,
                            new Progress<int>(p => progressForm.UpdateProgress(p)),
                            cts.Token);

                        // Если не было отмены - применяем изменения
                        if (!cts.IsCancellationRequested)
                        {
                            doc.Image = imageCopy;
                            doc.Invalidate();
                            progressForm.OperationCompleted();

                            // Ждем когда пользователь закроет форму прогресса
                            await Task.Run(() =>
                            {
                                while (progressForm.Visible)
                                {
                                    Thread.Sleep(100);
                                }
                            });
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        progressForm.Close();
                        MessageBox.Show("Операция была отменена", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        progressForm.Close();
                        MessageBox.Show($"Ошибка при обработке изображения: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        public class PluginInfo
        {
            public string Name { get; set; }
            public string Author { get; set; }
            public string Version { get; set; }
            public Type PluginType { get; set; }
            public bool IsEnabled { get; set; }
            public string AssemblyPath { get; set; } // Путь к DLL
        }

        private PluginConfig LoadPluginConfig()
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins.config");

            if (File.Exists(configPath))
            {
                try
                {
                    return JsonConvert.DeserializeObject<PluginConfig>(File.ReadAllText(configPath));
                }
                catch
                {
                    return new PluginConfig(); // Возвращаем конфиг по умолчанию
                }
            }
            return new PluginConfig();
        }

        private Dictionary<string, IPlugin> plugins = new Dictionary<string, IPlugin>();

        public List<PluginInfo> pluginsInfo = new List<PluginInfo>();

        private void LoadPlugins()
        {
            plugins.Clear();
            pluginsInfo.Clear();

            var config = LoadPluginConfig();
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            string[] files = Directory.GetFiles(folder, "*.dll");

            foreach (string file in files)
            {
                try
                {
                    Assembly assembly = Assembly.LoadFrom(file);

                    foreach (Type type in assembly.GetTypes())
                    {
                        Type iface = type.GetInterface("PluginInterface.IPlugin");

                        if (iface != null)
                        {
                            IPlugin plugin = (IPlugin)Activator.CreateInstance(type);

                            // Проверяем, нужно ли загружать этот плагин
                            bool shouldLoad = config.AutoLoadAll ||
                                            (config.EnabledPlugins.ContainsKey(plugin.Name) &&
                                             config.EnabledPlugins[plugin.Name]);

                            if (shouldLoad)
                            {
                                plugins.Add(plugin.Name, plugin);
                            }

                            var versionAttr = (VersionAttribute)Attribute.GetCustomAttribute(
                                type, typeof(VersionAttribute));

                            pluginsInfo.Add(new PluginInfo
                            {
                                Name = plugin.Name,
                                Author = plugin.Author,
                                Version = versionAttr != null ? $"{versionAttr.Major}.{versionAttr.Minor}" : "1.0",
                                PluginType = type,
                                IsEnabled = shouldLoad,
                                AssemblyPath = file
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка загрузки плагина: {ex.Message}");
                }
            }
        }

        private void CreatePluginsMenu()
        {
            фильтрыToolStripMenuItem.DropDownItems.Clear();

            var manageItem = new ToolStripMenuItem("Управление плагинами");
            manageItem.Click += (s, e) =>
            {
                var form = new PluginsInfoForm(pluginsInfo);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadPlugins(); // Перезагружаем плагины после изменения настроек
                    CreatePluginsMenu();
                }
            };
            фильтрыToolStripMenuItem.DropDownItems.Add(manageItem);

            фильтрыToolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());

            foreach (var plugin in plugins.Values)
            {
                var item = new ToolStripMenuItem(plugin.Name);
                item.Click += (sender, e) => ApplyPlugin(plugin);
                фильтрыToolStripMenuItem.DropDownItems.Add(item);
            }
        }

        //private void ShowPluginsInfo()
        //{
        //    var form = new PluginsInfoForm(pluginsInfo);
        //    form.ShowDialog();
        //}

        //private void ApplyPlugin(IPlugin plugin)
        //{
        //    if (ActiveMdiChild is FormDocument doc)
        //    {
        //        // Создаём копию изображения, чтобы не менять оригинал
        //        Bitmap imageCopy = new Bitmap(doc.Image);
        //        plugin.Transform(imageCopy);
        //        doc.Image = imageCopy;
        //        doc.Invalidate(); // Перерисовываем изображение
        //    }
        //}

        /// <summary>
        /// Текущий цвет
        /// </summary>
        public static Color CurrentColor { get; set; }

        /// <summary>
        /// Текущая толщина
        /// </summary>
        public static int CurrentWidth { get; set; }

        /// <summary>
        /// Текущий инструмент
        /// </summary>
        public Tools CurrentTool { get; set; }

        /// <summary>
        /// Ширина холста
        /// </summary>
        public int WidthImage { get; set; }

        /// <summary>
        /// Высота холста
        /// </summary>
        public int HeightImage { get; set; }

        public bool changed { get; set; }

        /// <summary>
        /// количество создаваемых окон для рисования, используется для их нэйминга
        /// </summary>
        public int count { get; set; }

        public MainForm()
        {
            InitializeComponent();
            CurrentColor = Color.Black;
            CurrentWidth = 1;
            WidthImage = 500;
            HeightImage = 500;
            changed = false;
            CurrentTool = Tools.Pen;
            count = 1;
            // Панель с цветами
            PopulateColorPanel();

            LoadPlugins();
            CreatePluginsMenu();
            //InitializePlugins();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Вставляем в правильном порядке элементы панели инструментов
            ToolStripControlHost toolHost = new ToolStripControlHost(panelTools);
            toolStrip1.Items.Insert(2, toolHost);
            chkFill.Text = "закрасить\nфигуру";
            ToolStripControlHost chkHost = new ToolStripControlHost(chkFill);
            toolStrip1.Items.Insert(3, chkHost);
        }

        // РАСПОЛОЖЕНИЕ ОКОН
        private void каскадомToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void слеваНаправоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void сверхуВнизToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void упорядочитьСвёрнутыеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        // НЕАКТИВНЫЕ БЕЗ ОКОН КНОПКИ
        private void рисунокToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            размерХолстаToolStripMenuItem.Enabled = !(ActiveMdiChild == null);
        }

        private void файлToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            сохранитьКакToolStripMenuItem.Enabled = ActiveMdiChild != null;
            сохранитьToolStripMenuItem.Enabled = ActiveMdiChild != null;
        }

        private void окнаToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            упорядочитьToolStripMenuItem.Enabled = ActiveMdiChild != null;
        }


        // КНОПКИ ВЫБОРА ИНСТРУМЕНТА
        private void btnPen_Click(object sender, EventArgs e)
        {
            CurrentTool = Tools.Pen;
            UpdateCursor();
        }

        private void btnEraser_Click(object sender, EventArgs e)
        {
            CurrentTool = Tools.Eraser;
            UpdateCursor();
        }

        private void btnBucket_Click(object sender, EventArgs e)
        {
            CurrentTool = Tools.Fill;
            UpdateCursor();
        }

        private void btnText_Click(object sender, EventArgs e)
        {
            CurrentTool = Tools.Text;
            UpdateCursor();
        }
        private void btnLine_Click(object sender, EventArgs e)
        {
            CurrentTool = Tools.Line;
            UpdateCursor();
        }

        private void btnEllipse_Click(object sender, EventArgs e)
        {
            CurrentTool = Tools.Ellipse;
            UpdateCursor();
        }

        private void btnCylinder_Click(object sender, EventArgs e)
        {
            CurrentTool = Tools.Cylinder;
            UpdateCursor();
        }

        // ВЫБОР ТОЛЩИНЫ ИЗ ПРЕДЛОЖЕННЫХ
        private void btnThick1_Click(object sender, EventArgs e)
        {
            CurrentWidth = 1;
        }

        private void btnThick2_Click(object sender, EventArgs e)
        {
            CurrentWidth = 10;
        }

        private void btnThick3_Click(object sender, EventArgs e)
        {
            CurrentWidth = 20;
        }

        // О ПРОГРАММЕ
        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AboutForm().ShowDialog();
        }

        // ВЫХОД
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // НЕ/ЗАКРАШЕННАЯ ФИГУРА
        private void chkFill_CheckedChanged(object sender, EventArgs e)
        {
            FormDocument.isFilled = chkFill.Checked;
        }

        // КООРДИНАТЫ КУРСОРА
        public void changeXY(int X, int Y)
        {
            toolStripLabel1.Text = $"X:{X}, Y:{Y}";
        }

        //УМЕНЬШЕНИЕ МАСШТАБА
        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (ActiveMdiChild is FormDocument doc)
            {
                doc.ZoomOut();
            }
        }

        //УВЕЛИЧЕНИЕ МАСШТАБА
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (ActiveMdiChild is FormDocument doc)
            {
                doc.ZoomIn();
            }
        }

        // ИЗМЕНЕНИЕ КУРСОРА
        public void UpdateCursor()
        {
            if (ActiveMdiChild is FormDocument doc)
            {
                switch (CurrentTool)
                {
                    case Tools.Pen:
                    case Tools.Line:
                    case Tools.Ellipse:
                    case Tools.Cylinder:
                        doc.Cursor = Cursors.Cross;
                        break;
                    case Tools.Text:
                        doc.Cursor = Cursors.IBeam;
                        break;
                    default:
                        doc.Cursor = Cursors.Default;
                        break;
                }
            }
        }

        // ПАЛИТРА
        private void btnPalette_Click(object sender, EventArgs e)
        {
            var dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                CurrentColor = dlg.Color;
            }
        }

        // ОКНО: ИЗМЕНЕНИЕ РАЗМЕРА ХОЛСТА
        private void размерХолстаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CanvasSizeForm size = new CanvasSizeForm(this);
            if (size.ShowDialog() == DialogResult.OK)
                ((FormDocument)ActiveMdiChild).changeSize();
        }

        // ОКНО: ИЗМЕНЕНИЕ ТОЛЩИНЫ
        private void toolStripEnterWidth_Click(object sender, EventArgs e)
        {
            using (ThicknessForm form = new ThicknessForm(CurrentWidth))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    CurrentWidth = form.Thickness;
                }
            }
        }

        // ПАНЕЛЬ С ОСНОВНЫМИ ЦВЕТАМИ
        private void PopulateColorPanel()
        {
            // Очистим, если что-то уже было
            colorPanel.Controls.Clear();

            // Цвета палитры (2 ряда по 6 цветов)
            Color[] colors = {
            Color.Black, Color.Gray, Color.White, Color.Red, Color.Orange, Color.Yellow,
            Color.Green, Color.Blue, Color.Purple, Color.Brown, Color.Pink, Color.Cyan
            };

            foreach (var color in colors)
            {
                Button colorButton = new Button
                {
                    BackColor = color,
                    Width = 30,
                    Height = 30,
                    Margin = new Padding(3),
                    FlatStyle = FlatStyle.Flat
                };
                colorButton.Click += (s, e) => { CurrentColor = color; };
                colorPanel.Controls.Add(colorButton);
            }
        }




        // ФАЙЛ
        private void новыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDocument img = new FormDocument(this);
            img.MdiParent = this;
            img.Show();
            count++;
        }
        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "All files|*.*|*.bmp|*.bmp|*.jpg|*.jpg|*.png|*.png";
            if (dlg.ShowDialog() == DialogResult.OK && checkFormat(dlg.FileName))
            {
                FormDocument img = new FormDocument(this, dlg.FileName);
                img.MdiParent = this;
                img.Show();
            }
        }
        public void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveMdiChild != null && checkSave(ActiveMdiChild.Text))
                сохранитьКакToolStripMenuItem_Click(sender, e);
            else
            {
                ((FormDocument)ActiveMdiChild).Image.Save(ActiveMdiChild.Text);
                changed = true;
                ((FormDocument)ActiveMdiChild).localChanged = false;
            }
        }

        private void сохранитьКакToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var dlg = new SaveFileDialog();
            dlg.Filter = "*.bmp|*.bmp|*.jpg|*.jpg|*.png|*.png|All files|*.*";
            dlg.FileName = $"{((FormDocument)ActiveMdiChild).Text}";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ((FormDocument)ActiveMdiChild).Image.Save(dlg.FileName);
                changed = true;
                ((FormDocument)ActiveMdiChild).localChanged = false;
                ActiveMdiChild.Text = dlg.FileName;
            }
        }
        private bool checkFormat(string s)
        {
            if (s[s.Length - 3] == 'b' && s[s.Length - 2] == 'm' && s[s.Length - 1] == 'p' || s[s.Length - 3] == 'j' && s[s.Length - 2] == 'p' && s[s.Length - 1] == 'g' || s[s.Length - 3] == 'p' && s[s.Length - 2] == 'n' && s[s.Length - 1] == 'g')
                return true;
            else
            {
                MessageBox.Show("Неподходящий формат файла!");
                return false;
            }
        }
        private bool checkSave(string s)
        {
            if (s[0] == 'I' && s[1] == 'm' && s[2] == 'a' && s[3] == 'g' && s[4] == 'e')
                return true;
            else
                return false;
        }
    }
}
