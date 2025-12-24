using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ЛР__2_TreeView.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PasswordHash { get; set; }

        public string Salt { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public bool IsAdmin { get; set; } = false;
        public bool IsActive { get; set; } = true;

        // Генерация соли
        public static string GenerateSalt()
        {
            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        // Генерация хеша пароля с использованием соли
        public static string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password + salt);
                byte[] hashBytes = sha256.ComputeHash(passwordBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        // Проверка пароля
        public static bool VerifyPassword(string password, string storedHash, string salt)
        {
            string hashedPassword = HashPassword(password, salt);
            return hashedPassword == storedHash;
        }

        // Аутентификация пользователя
        public static (bool,bool) Login(string name, string password)
        {
            try
            {
                using (var db = new UserContext())
                {
                    var user = db.Users.FirstOrDefault(u => u.Name == name && u.IsActive);
                    if (user != null && VerifyPassword(password, user.PasswordHash, user.Salt))
                    {
                        SetCurrentUser(user.Name); // Устанавливаем текущего пользователя
                        return (true,user.IsAdmin); // Возвращаем успех и статус администратора
                    }
                    return (false,false); // Авторизация не удалась
                }
            }
            catch
            {
                return (false, false); // Ошибка при авторизации
            }
        }

        // Статическое свойство для хранения имени текущего пользователя
        public static string CurrentUser { get; private set; }

        // Метод для установки текущего пользователя после успешной аутентификации
        public static void SetCurrentUser(string username)
        {
            CurrentUser = username;
        }

        // Метод для сброса текущего пользователя (например, при выходе из системы)
        public static void ClearCurrentUser()
        {
            CurrentUser = null;
        }
    }
}
