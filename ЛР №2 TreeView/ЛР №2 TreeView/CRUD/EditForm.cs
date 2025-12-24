using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ЛР__2_TreeView
{
    public partial class EditForm : Form
    {
        public EditForm()
        {
            InitializeComponent();
        }

        private void EditForm_Load(object sender, EventArgs e)
        {

        }

        // Виртуальный метод для валидации данных
        protected virtual bool ValidateData()
        {
            // Базовая реализация (по умолчанию данные считаются валидными)
            return true;
        }

        // Флаг для определения режима (редактирование или добавление)
        public bool isEditMode { get; set; } = false;

        private void btnOk_Click(object sender, EventArgs e)
        {
            // Вызов метода валидации
            if (!ValidateData())
            {
                return; // Данные не валидны, форма не закрывается
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
