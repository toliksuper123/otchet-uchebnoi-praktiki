using Microsoft.Data.Sqlite;
using System.Data;
using System.IO;

namespace PCPickerApp.Data
{
    public class DatabaseContext
    {
        private readonly string _connectionString;

        public DatabaseContext()
        {
            // Путь к базе данных в папке сборки
            var basePath = System.AppDomain.CurrentDomain.BaseDirectory;
            var dbPath = Path.Combine(basePath, "Data", "pcpicker.db");

            // Проверка
            if (!File.Exists(dbPath))
            {
                // Создаем папку и копируем базу, если нужно
                var sourceDb = Path.Combine(Directory.GetCurrentDirectory(), "Data", "pcpicker.db");
                if (File.Exists(sourceDb))
                {
                    Directory.CreateDirectory(Path.Combine(basePath, "Data"));
                    File.Copy(sourceDb, dbPath, true);
                }
                else
                {
                    throw new FileNotFoundException($"Файл базы данных не найден: {dbPath}");
                }
            }

            _connectionString = $"Data Source={dbPath};";
        }

        public IDbConnection CreateConnection()
        {
            return new SqliteConnection(_connectionString);
        }
    }
}