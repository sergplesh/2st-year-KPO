using ЛР__2_TreeView.Models;

namespace ЛР__2_TreeView
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            //var db = new UserContext();
            //db.Database.EnsureCreated();
            ApplicationConfiguration.Initialize();

            while (true)
            {
                // Открываем форму авторизации
                var loginForm = new LoginForm();
                loginForm.ShowDialog();

                // Проверяем результат авторизации
                var (success, isAdmin) = User.Login(loginForm.UserName, loginForm.Password);

                if (success)
                {
                    if (isAdmin)
                    {
                        // Если пользователь — администратор, открываем форму управления пользователями
                        var userManagementForm = new UserManagementForm();
                        userManagementForm.ShowDialog(); // Блокируем поток до закрытия формы
                    }
                    else
                    {
                        // Если пользователь не администратор, открываем главную форму
                        var mainForm = new MainForm();
                        mainForm.ShowDialog(); // Блокируем поток до закрытия формы
                    }
                }
                else
                {
                    MessageBox.Show("Неверный пароль или логин", "Вход в систему",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}