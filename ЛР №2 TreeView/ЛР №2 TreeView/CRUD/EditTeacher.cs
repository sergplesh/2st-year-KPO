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
    public partial class EditTeacher : EditForm
    {
        public EditTeacher()
        {
            InitializeComponent();
        }

        public string NameTeacher
        {
            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }

        public string EmailTeacher
        {
            get { return textBox2.Text; }
            set { textBox2.Text = value; }
        }

        private void EditTeacher_Load(object sender, EventArgs e)
        {
            // Изменение текста кнопки и заголовка формы в зависимости от режима
            if (isEditMode)
            {
                this.Text = "Редактирование преподавателя";
            }
            else
            {
                this.Text = "Добавление преподавателя";
            }
        }

        // Переопределение метода валидации
        protected override bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(NameTeacher))
            {
                MessageBox.Show("Поле 'Имя преподавателя' не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false; // Данные не валидны
            }

            return true; // Данные валидны
        }
    }
}
