using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ЛР__2_TreeView
{
    public partial class EditClass : EditForm
    {
        public EditClass()
        {
            InitializeComponent();
        }

        public bool isEditMode { get; set; } = false;

        public string RoomClass
        {
            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }

        private void EditClass_Load(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                this.Text = "Редактирование занятия";
            }
            else
            {
                this.Text = "Добавление занятия";
            }
        }

        // Переопределение метода валидации
        protected override bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(RoomClass))
            {
                MessageBox.Show("Поле 'Аудитория' не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false; // Данные не валидны
            }

            return true; // Данные валидны
        }
    }
}
