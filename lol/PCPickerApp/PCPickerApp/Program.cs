using System;
using System.IO;
using System.Windows.Forms;

namespace PCPickerApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Путь к базе данных
            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var dbPath = Path.Combine(basePath, "Data", "pcpicker.db");

            // Проверяем существование базы
            if (!File.Exists(dbPath))
            {
                MessageBox.Show($"База данных не найдена!\nПуть: {dbPath}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Создаем таблицу Users если её нет
            CreateUsersTableIfNotExists(dbPath);

            // Показываем форму входа
            var loginForm = new LoginForm(dbPath);

            // Повторяем пока пользователь не авторизуется или не закроет приложение
            while (true)
            {
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.IsAuthenticated)
                {
                    // Если авторизовался - показываем главную форму
                    Application.Run(new Form1());
                    break;
                }
                else
                {
                    // Если нажал отмену или закрыл форму
                    var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        break; // Выход из приложения
                    }

                    // Продолжаем показывать форму входа
                    loginForm = new LoginForm(dbPath);
                }
            }
        }

        static void CreateUsersTableIfNotExists(string dbPath)
        {
            try
            {
                using (var connection = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={dbPath};"))
                {
                    connection.Open();

                    string createTableSql = @"
                        CREATE TABLE IF NOT EXISTS Users (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Email TEXT NOT NULL UNIQUE,
                            Phone TEXT NOT NULL,
                            FullName TEXT NOT NULL,
                            PasswordHash TEXT NOT NULL,
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                        )";

                    using (var cmd = new Microsoft.Data.Sqlite.SqliteCommand(createTableSql, connection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания таблицы пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}