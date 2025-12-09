using Microsoft.Data.Sqlite;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace PCPickerApp
{
    public partial class RegisterForm : Form
    {
        private readonly string _dbPath;

        public RegisterForm(string dbPath)
        {
            InitializeComponent();
            _dbPath = dbPath;

            // Настройка формы
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка email
            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Введите корректный email!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка пароля
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Пароль должен быть не менее 6 символов!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SqliteConnection($"Data Source={_dbPath};"))
                {
                    connection.Open();

                    // Проверка, не зарегистрирован ли уже email
                    string checkSql = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                    using (var checkCmd = new SqliteCommand(checkSql, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        long count = (long)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Пользователь с таким email уже зарегистрирован!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Хеширование пароля
                    string passwordHash = HashPassword(txtPassword.Text);

                    // Добавление пользователя
                    string insertSql = @"
                        INSERT INTO Users (Email, Phone, FullName, PasswordHash)
                        VALUES (@Email, @Phone, @FullName, @PasswordHash)";

                    using (var insertCmd = new SqliteCommand(insertSql, connection))
                    {
                        insertCmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        insertCmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                        insertCmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                        insertCmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка",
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

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}