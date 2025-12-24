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
    public partial class ThicknessForm : Form
    {
        public ThicknessForm()
        {
            InitializeComponent();
        }
        public int Thickness { get; private set; } // Выбранная толщина

        public ThicknessForm(int currentThickness)
        {
            InitializeComponent();
            textBoxThickness.Text = currentThickness.ToString();
            textBoxThickness.KeyPress += TextBoxThickness_KeyPress;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBoxThickness.Text, out int thickness) && thickness >= 1 && thickness <= 500)
            {
                Thickness = thickness;
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Введите число от 1 до 500!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TextBoxThickness_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Запрещаем ввод нецифровых символов
            }
        }
    }
}
