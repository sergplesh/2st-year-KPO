using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ЛР__2_TreeView.Models;

namespace ЛР__2_TreeView
{
    public partial class UserManagementForm : Form
    {
        public UserManagementForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (var db = new UserContext())
            {
                var users = db.Users.ToList();
                listViewUsers.Items.Clear();

                foreach (var user in users)
                {
                    var item = new ListViewItem(new[]
                    {
                        user.Name,
                        user.IsAdmin ? "Да" : "Нет",
                        user.IsActive ? "Активен" : "Заблокирован"
                    });
                    item.Tag = user.Id;
                    listViewUsers.Items.Add(item);
                }
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            var registerForm = new RegisterForm();
            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (listViewUsers.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите пользователя для редактирования.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int userId = (int)listViewUsers.SelectedItems[0].Tag;
            using (var db = new UserContext())
            {
                var user = db.Users.Find(userId);
                if (user != null)
                {
                    var editForm = new EditUserForm(user);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        db.SaveChanges();
                        LoadUsers();
                    }
                }
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            // Проверяем, выбран ли пользователь
            if (listViewUsers.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите пользователя для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Запрашиваем подтверждение удаления
            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить пользователя?", // Текст сообщения
                "Подтверждение удаления", // Заголовок окна
                MessageBoxButtons.YesNo, // Кнопки "Да" и "Нет"
                MessageBoxIcon.Question, // Иконка вопроса
                MessageBoxDefaultButton.Button2 // По умолчанию выбрана кнопка "Нет"
            );

            // Если пользователь подтвердил удаление (нажал "Да")
            if (result == DialogResult.Yes)
            {
                int userId = (int)listViewUsers.SelectedItems[0].Tag;
                using (var db = new UserContext())
                {
                    var user = db.Users.Find(userId);
                    if (user != null)
                    {
                        db.Users.Remove(user); // Удаляем пользователя
                        db.SaveChanges(); // Сохраняем изменения в базе данных
                        LoadUsers(); // Обновляем список пользователей
                    }
                }
            }
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение выхода",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Закрываем текущую форму
                this.Close();

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }
    }
}
