#nullable disable
using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PCPickerApp
{
    public partial class Form1 : Form
    {
        private string _dbPath = string.Empty;

        public Form1()
        {
            InitializeComponent();
            SetupDataGridView();
            SetupDatabasePath();
        }

        private void SetupDatabasePath()
        {
            try
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                _dbPath = Path.Combine(basePath, "Data", "pcpicker.db");

                if (!File.Exists(_dbPath))
                {
                    MessageBox.Show($"База данных не найдена!\nПуть: {_dbPath}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _dbPath = string.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
                _dbPath = string.Empty;
            }
        }

        private void SetupDataGridView()
        {
            dgvComponents.AutoGenerateColumns = true;
            dgvComponents.ColumnHeadersDefaultCellStyle.BackColor = Color.LightBlue;
            dgvComponents.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgvComponents.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dgvComponents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadData()
        {
            try
            {
                if (string.IsNullOrEmpty(_dbPath) || !File.Exists(_dbPath))
                {
                    MessageBox.Show("Файл базы данных не найден!", "Ошибка");
                    return;
                }

                string connectionString = $"Data Source={_dbPath};";

                using (var conn = new SqliteConnection(connectionString))
                {
                    conn.Open();
                    LoadCategories(conn);
                    LoadComponents(conn);
                }

                MessageBox.Show("Данные успешно загружены!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void LoadCategories(SqliteConnection conn)
        {
            try
            {
                cbCategoryFilter.Items.Clear();
                cbCategoryFilter.Items.Add("Все категории");

                string sql = "SELECT Name FROM Category ORDER BY Name";
                using (var cmd = new SqliteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var name = reader["Name"]?.ToString();
                        if (!string.IsNullOrEmpty(name))
                        {
                            cbCategoryFilter.Items.Add(name);
                        }
                    }
                }

                cbCategoryFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}");
            }
        }

        private void LoadComponents(SqliteConnection conn, int? categoryId = null)
        {
            try
            {
                string sql = @"
                    SELECT 
                        c.Id as [ID],
                        c.Name as [Название],
                        cat.Name as [Категория],
                        c.Manufacturer as [Производитель],
                        c.Price as [Цена],
                        c.Description as [Описание]
                    FROM Component c 
                    JOIN Category cat ON c.CategoryId = cat.Id";

                if (categoryId.HasValue)
                {
                    sql += $" WHERE c.CategoryId = {categoryId.Value}";
                }

                sql += " ORDER BY c.Name";

                // Упрощенный способ без SqliteDataAdapter
                var dataTable = new DataTable();
                using (var cmd = new SqliteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    dataTable.Load(reader);
                }

                dgvComponents.DataSource = dataTable;

                if (dgvComponents.Columns.Contains("Цена"))
                {
                    dgvComponents.Columns["Цена"].DefaultCellStyle.Format = "N2 ₽";
                    dgvComponents.Columns["Цена"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                }

                if (dgvComponents.Columns.Contains("ID"))
                {
                    dgvComponents.Columns["ID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки компонентов: {ex.Message}");
            }
        }

        private void cbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_dbPath) && File.Exists(_dbPath))
            {
                string connectionString = $"Data Source={_dbPath};";
                using (var conn = new SqliteConnection(connectionString))
                {
                    conn.Open();
                    LoadComponents(conn);
                }
            }
        }

        private void btnLoadData_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}