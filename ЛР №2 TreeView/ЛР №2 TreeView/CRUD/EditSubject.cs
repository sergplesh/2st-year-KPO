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
    public partial class EditSubject : EditForm
    {
        public EditSubject()
        {
            InitializeComponent();
        }

        public string NameSubject
        {
            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }

        private void EditSubject_Load(object sender, EventArgs e)
        {
            // Изменение текста кнопки и заголовка формы в зависимости от режима
            if (isEditMode)
            {
                this.Text = "Редактирование предмета";
            }
            else
            {
                this.Text = "Добавление предмета";
            }
        }

        // Переопределение метода валидации
        protected override bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(NameSubject))
            {
                MessageBox.Show("Поле 'Название предмета' не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false; // Данные не валидны
            }

            return true; // Данные валидны
        }
    }
}
