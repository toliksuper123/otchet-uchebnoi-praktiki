using Microsoft.Data.Sqlite;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace PCPickerApp
{
    public partial class LoginForm : Form
    {
        private readonly string _dbPath;
        public bool IsAuthenticated { get; private set; } = false;

        public LoginForm(string dbPath)
        {
            InitializeComponent();
            _dbPath = dbPath;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите email и пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SqliteConnection($"Data Source={_dbPath};"))
                {
                    connection.Open();

                    string sql = "SELECT Id, PasswordHash, FullName FROM Users WHERE Email = @Email";
                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Пользователь не найден!", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            string storedHash = reader["PasswordHash"].ToString();
                            string inputHash = HashPassword(txtPassword.Text);

                            if (storedHash == inputHash)
                            {
                                IsAuthenticated = true;
                                string userName = reader["FullName"].ToString();
                                MessageBox.Show($"Добро пожаловать, {userName}!", "Успешный вход",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Неверный пароль!", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка входа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var registerForm = new RegisterForm(_dbPath);
            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                // После успешной регистрации можно очистить поля или оставить как есть
                txtPassword.Clear();
            }
        }
    }
}