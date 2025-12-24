using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class CanvasSizeForm : Form
    {
        public CanvasSizeForm()
        {
            InitializeComponent();
        }

        MainForm mainForm;
        public CanvasSizeForm(MainForm m)
        {
            InitializeComponent();
            mainForm = m;
            textBox1.Text = $"{mainForm.WidthImage}";
            textBox2.Text = $"{mainForm.HeightImage}";
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int w))
            {
                if (w < 1 || w > 1275)
                {
                    MessageBox.Show("Ширина должна быть от 1 до 1275!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox1.Text = mainForm.WidthImage.ToString(); // Возвращаем предыдущее значение
                }
            }
            else if (!string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Введите число!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Text = mainForm.WidthImage.ToString();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox2.Text, out int h))
            {
                if (h < 1 || h > 600)
                {
                    MessageBox.Show("Высота должна быть от 1 до 600!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox2.Text = mainForm.HeightImage.ToString(); // Возвращаем предыдущее значение
                }
            }
            else if (!string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Введите число!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Text = mainForm.HeightImage.ToString();
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int width) && int.TryParse(textBox2.Text, out int height))
            {
                if (width >= 1 && width <= 1275 && height >= 1 && height <= 600)
                {
                    mainForm.WidthImage = width;
                    mainForm.HeightImage = height;
                    this.DialogResult = DialogResult.OK; // Закрываем окно только если всё ОК
                }
                else
                {
                    MessageBox.Show("Введите корректные размеры (Ширина: 1-1275, Высота: 1-600)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void CanvasSizeForm_Load(object sender, EventArgs e)
        {

        }
    }
}
