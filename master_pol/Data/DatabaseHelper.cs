using System;
using System.Data;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace master_pol.Data
{
    public static class DatabaseHelper
    {
        // Строка подключения к PostgreSQL
        private static readonly string connectionString =
            "Host=localhost;Port=5432;Database=predpriatie;" +
            "Username=postgres;Password=qweasd;" +
            "Pooling=true;Minimum Pool Size=1;Maximum Pool Size=20;" +
            "Timeout=30;CommandTimeout=300";

        /// <summary>
        /// Получить соединение с базой данных
        /// </summary>
        public static NpgsqlConnection GetConnection()
        {
            try
            {
                var connection = new NpgsqlConnection(connectionString);
                return connection;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка создания соединения", ex);
                return null;
            }
        }

        /// <summary>
        /// Выполнить SQL-запрос и вернуть DataTable
        /// </summary>
        public static DataTable ExecuteQuery(string query)
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    using (var adapter = new NpgsqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка выполнения запроса", ex);
            }

            return dataTable;
        }

        /// <summary>
        /// Выполнить SQL-команду без возврата данных
        /// </summary>
        public static int ExecuteNonQuery(string query)
        {
            int rowsAffected = 0;

            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка выполнения команды", ex);
            }

            return rowsAffected;
        }

        /// <summary>
        /// Проверить соединение с базой данных
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return connection.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Показать ошибку в MessageBox
        /// </summary>
        private static void ShowError(string title, Exception ex)
        {
            MessageBox.Show(
                $"{title}:\n{ex.Message}\n\nДетали:\n{ex.InnerException?.Message}",
                "Ошибка базы данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}
