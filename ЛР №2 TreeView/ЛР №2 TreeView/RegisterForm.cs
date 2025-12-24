using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using ЛР__2_TreeView.Models;

namespace ЛР__2_TreeView
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Поле 'Логин' не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Данные не валидны
            }

            // Валидация пароля
            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Пароль должен содержать не менее 8 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка уникальности логина
            using (var db = new UserContext())
            {
                if (db.Users.Any(u => u.Name == username))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Создание нового пользователя
                string salt = User.GenerateSalt();
                string passwordHash = User.HashPassword(password, salt);

                var newUser = new User
                {
                    Name = username,
                    PasswordHash = passwordHash,
                    Salt = salt,
                    IsAdmin = chkIsAdmin.Checked,
                    IsActive = true
                };

                db.Users.Add(newUser);
                db.SaveChanges();

                MessageBox.Show("Пользователь успешно зарегистрирован.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; // Закрываем форму с результатом OK
                this.Close();
            }
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}