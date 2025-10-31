using System;
using System.Data;
using Microsoft.Data.Sqlite;
using EmployeeManagement.Models;

namespace EmployeeManagement.Data
{
    /// <summary>
    /// Lớp quản lý kết nối và thao tác với cơ sở dữ liệu SQLite
    /// </summary>
    public class DatabaseService : IDisposable
    {
        private readonly string _connectionString;
        private SqliteConnection? _connection;

        public DatabaseService(string dbPath = "employees.db")
        {
            _connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        /// <summary>
        /// Khởi tạo cơ sở dữ liệu và tạo bảng nếu chưa có
        /// </summary>
        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Employees (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Salary REAL NOT NULL
                )";

            using var command = new SqliteCommand(createTableQuery, connection);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// CREATE - Thêm nhân viên mới
        /// </summary>
        public int CreateEmployee(Employee employee)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string insertQuery = @"
                INSERT INTO Employees (FirstName, LastName, Salary)
                VALUES (@FirstName, @LastName, @Salary);
                SELECT last_insert_rowid();";

            using var command = new SqliteCommand(insertQuery, connection);
            command.Parameters.AddWithValue("@FirstName", employee.FirstName);
            command.Parameters.AddWithValue("@LastName", employee.LastName);
            command.Parameters.AddWithValue("@Salary", employee.Salary);

            var result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        /// <summary>
        /// READ - Lấy tất cả nhân viên
        /// </summary>
        public List<Employee> GetAllEmployees()
        {
            var employees = new List<Employee>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string selectQuery = "SELECT Id, FirstName, LastName, Salary FROM Employees";

            using var command = new SqliteCommand(selectQuery, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                employees.Add(new Employee
                {
                    Id = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Salary = reader.GetDecimal(3)
                });
            }

            return employees;
        }

        /// <summary>
        /// READ - Lấy nhân viên theo ID
        /// </summary>
        public Employee? GetEmployeeById(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string selectQuery = "SELECT Id, FirstName, LastName, Salary FROM Employees WHERE Id = @Id";

            using var command = new SqliteCommand(selectQuery, connection);
            command.Parameters.AddWithValue("@Id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Employee
                {
                    Id = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Salary = reader.GetDecimal(3)
                };
            }

            return null;
        }

        /// <summary>
        /// UPDATE - Cập nhật thông tin nhân viên
        /// </summary>
        public bool UpdateEmployee(Employee employee)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string updateQuery = @"
                UPDATE Employees
                SET FirstName = @FirstName, LastName = @LastName, Salary = @Salary
                WHERE Id = @Id";

            using var command = new SqliteCommand(updateQuery, connection);
            command.Parameters.AddWithValue("@Id", employee.Id);
            command.Parameters.AddWithValue("@FirstName", employee.FirstName);
            command.Parameters.AddWithValue("@LastName", employee.LastName);
            command.Parameters.AddWithValue("@Salary", employee.Salary);

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        /// <summary>
        /// DELETE - Xóa nhân viên
        /// </summary>
        public bool DeleteEmployee(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string deleteQuery = "DELETE FROM Employees WHERE Id = @Id";

            using var command = new SqliteCommand(deleteQuery, connection);
            command.Parameters.AddWithValue("@Id", id);

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        /// <summary>
        /// Kiểm tra trùng thông tin nhân viên
        /// </summary>
        public bool IsDuplicate(string firstName, string lastName, decimal salary, int? excludeId = null)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string query = @"
                SELECT COUNT(*) FROM Employees
                WHERE FirstName = @FirstName AND LastName = @LastName AND Salary = @Salary";

            if (excludeId.HasValue)
            {
                query += " AND Id != @Id";
            }

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", firstName);
            command.Parameters.AddWithValue("@LastName", lastName);
            command.Parameters.AddWithValue("@Salary", salary);

            if (excludeId.HasValue)
            {
                command.Parameters.AddWithValue("@Id", excludeId.Value);
            }

            var count = Convert.ToInt32(command.ExecuteScalar());
            return count > 0;
        }

        /// <summary>
        /// Xóa tất cả dữ liệu (dùng cho mục đích test)
        /// </summary>
        public void ClearAllEmployees()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string deleteQuery = "DELETE FROM Employees";
            using var command = new SqliteCommand(deleteQuery, connection);
            command.ExecuteNonQuery();
        }

        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}
