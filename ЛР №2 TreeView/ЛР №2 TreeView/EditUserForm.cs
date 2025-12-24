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
    public partial class EditUserForm : Form
    {
        private User _user;
        private UserContext _db;

        public EditUserForm(User user)
        {
            InitializeComponent();
            _user = user;
            _db = new UserContext();
            LoadUserData();
        }

        private void LoadUserData()
        {
            txtUsername.Text = _user.Name;
            chkIsAdmin.Checked = _user.IsAdmin;
            chkIsActive.Checked = _user.IsActive;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // Проверка уникальности логина
            if (_db.Users.Any(u => u.Name == username && u.Id != _user.Id))
            {
                MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка сложности пароля
            if (!string.IsNullOrEmpty(password) && !IsPasswordValid(password))
            {
                MessageBox.Show("Пароль должен содержать не менее 8 символов, включая цифры и буквы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Обновление данных пользователя
            _user.Name = username;
            _user.IsAdmin = chkIsAdmin.Checked;
            _user.IsActive = chkIsActive.Checked;

            if (!string.IsNullOrEmpty(password))
            {
                string salt = User.GenerateSalt();
                string passwordHash = User.HashPassword(password, salt);
                _user.PasswordHash = passwordHash;
                _user.Salt = salt;
            }

            _db.SaveChanges();
            DialogResult = DialogResult.OK;
            Close();
        }

        // Валидация сложности пароля
        private bool IsPasswordValid(string password)
        {
            return password.Length >= 8 && password.Any(char.IsDigit) && password.Any(char.IsLetter);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
