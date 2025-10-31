using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeManagement.Models;
using EmployeeManagement.Data;
using EmployeeManagement.Services;

namespace EmployeeManagement
{
    class Program
    {
        private static DatabaseService _dbService = null!;
        private static DisplayService _displayService = null!;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            _dbService = new DatabaseService();
            _displayService = new DisplayService();

            // Tạo dữ liệu mẫu nếu database trống
            InitializeSampleData();

            // Menu chính
            bool exit = false;
            while (!exit)
            {
                ShowMainMenu();
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DisplayAllEmployees();
                        break;
                    case "2":
                        AddEmployee();
                        break;
                    case "3":
                        UpdateEmployee();
                        break;
                    case "4":
                        DeleteEmployee();
                        break;
                    case "5":
                        ExportMenu();
                        break;
                    case "6":
                        SearchEmployee();
                        break;
                    case "7":
                        SortMenu();
                        break;
                    case "8":
                        AddMultipleEmployees();
                        break;
                    case "9":
                        GenerateRandomEmployees();
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Cảm ơn bạn đã sử dụng chương trình!");
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng thử lại.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
                    Console.ReadKey();
                }
            }

            _dbService.Dispose();
        }

        static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     HỆ THỐNG QUẢN LÝ THÔNG TIN NHÂN VIÊN CÔNG TY          ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Hiển thị tất cả nhân viên                              ║");
            Console.WriteLine("║  2. Thêm nhân viên mới                                     ║");
            Console.WriteLine("║  3. Cập nhật thông tin nhân viên                           ║");
            Console.WriteLine("║  4. Xóa nhân viên                                          ║");
            Console.WriteLine("║  5. Xuất dữ liệu (TXT/CSV/JSON/XML)                        ║");
            Console.WriteLine("║  6. Tìm kiếm nhân viên                                     ║");
            Console.WriteLine("║  7. Sắp xếp danh sách                                      ║");
            Console.WriteLine("║  8. Thêm nhiều nhân viên (While loop)                      ║");
            Console.WriteLine("║  9. Tạo dữ liệu ngẫu nhiên (10-100 nhân viên)              ║");
            Console.WriteLine("║  0. Thoát                                                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.Write("Nhập lựa chọn của bạn: ");
        }

        static void InitializeSampleData()
        {
            var employees = _dbService.GetAllEmployees();
            if (employees.Count == 0)
            {
                Console.WriteLine("Đang khởi tạo dữ liệu mẫu...");

                var sampleEmployees = new List<Employee>
                {
                    new Employee(0, "Nguyen", "Van A", 15000000),
                    new Employee(0, "Tran", "Thi B", 18000000),
                    new Employee(0, "Le", "Van C", 22000000),
                    new Employee(0, "Pham", "Thi D", 20000000),
                    new Employee(0, "Hoang", "Van E", 25000000),
                    new Employee(0, "Vu", "Thi F", 17000000),
                    new Employee(0, "Do", "Van G", 19000000),
                    new Employee(0, "Nguyen", "Thi H", 21000000),
                    new Employee(0, "Truong", "Van I", 23000000),
                    new Employee(0, "Dang", "Thi K", 16000000)
                };

                foreach (var emp in sampleEmployees)
                {
                    _dbService.CreateEmployee(emp);
                }

                Console.WriteLine("✓ Đã tạo 10 nhân viên mẫu.");
            }
        }

        static void DisplayAllEmployees()
        {
            Console.Clear();
            Console.WriteLine("=== DANH SÁCH TẤT CẢ NHÂN VIÊN ===\n");

            var employees = _dbService.GetAllEmployees();
            _displayService.DisplayEmployeesTable(employees);
        }

        static void AddEmployee()
        {
            Console.Clear();
            Console.WriteLine("=== THÊM NHÂN VIÊN MỚI ===\n");

            try
            {
                Console.Write("Nhập First Name: ");
                string firstName = Console.ReadLine() ?? "";

                Console.Write("Nhập Last Name: ");
                string lastName = Console.ReadLine() ?? "";

                Console.Write("Nhập Salary: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal salary) || salary <= 0)
                {
                    Console.WriteLine("✗ Lương không hợp lệ!");
                    return;
                }

                // Kiểm tra trùng
                if (_dbService.IsDuplicate(firstName, lastName, salary))
                {
                    Console.WriteLine("⚠ Cảnh báo: Nhân viên với thông tin tương tự đã tồn tại!");
                    Console.Write("Bạn có muốn tiếp tục thêm? (Y/N): ");
                    if (Console.ReadLine()?.ToUpper() != "Y")
                    {
                        return;
                    }
                }

                var employee = new Employee(0, firstName, lastName, salary);
                int id = _dbService.CreateEmployee(employee);

                Console.WriteLine($"\n✓ Đã thêm nhân viên thành công với ID: {id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Lỗi: {ex.Message}");
            }
        }

        static void UpdateEmployee()
        {
            Console.Clear();
            Console.WriteLine("=== CẬP NHẬT THÔNG TIN NHÂN VIÊN ===\n");

            try
            {
                Console.Write("Nhập ID nhân viên cần cập nhật: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("✗ ID không hợp lệ!");
                    return;
                }

                var employee = _dbService.GetEmployeeById(id);
                if (employee == null)
                {
                    Console.WriteLine("✗ Không tìm thấy nhân viên!");
                    return;
                }

                Console.WriteLine($"\nThông tin hiện tại: {employee}");
                Console.WriteLine();

                Console.Write($"Nhập First Name mới [{employee.FirstName}]: ");
                string firstName = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(firstName))
                    firstName = employee.FirstName;

                Console.Write($"Nhập Last Name mới [{employee.LastName}]: ");
                string lastName = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(lastName))
                    lastName = employee.LastName;

                Console.Write($"Nhập Salary mới [{employee.Salary}]: ");
                string salaryInput = Console.ReadLine() ?? "";
                decimal salary = employee.Salary;
                if (!string.IsNullOrWhiteSpace(salaryInput))
                {
                    if (!decimal.TryParse(salaryInput, out salary) || salary <= 0)
                    {
                        Console.WriteLine("✗ Lương không hợp lệ!");
                        return;
                    }
                }

                employee.FirstName = firstName;
                employee.LastName = lastName;
                employee.Salary = salary;

                if (_dbService.UpdateEmployee(employee))
                {
                    Console.WriteLine("\n✓ Đã cập nhật thông tin nhân viên thành công!");
                }
                else
                {
                    Console.WriteLine("\n✗ Cập nhật thất bại!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Lỗi: {ex.Message}");
            }
        }

        static void DeleteEmployee()
        {
            Console.Clear();
            Console.WriteLine("=== XÓA NHÂN VIÊN ===\n");

            try
            {
                Console.Write("Nhập ID nhân viên cần xóa: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("✗ ID không hợp lệ!");
                    return;
                }

                var employee = _dbService.GetEmployeeById(id);
                if (employee == null)
                {
                    Console.WriteLine("✗ Không tìm thấy nhân viên!");
                    return;
                }

                Console.WriteLine($"\nThông tin nhân viên: {employee}");
                Console.Write("Bạn có chắc chắn muốn xóa? (Y/N): ");

                if (Console.ReadLine()?.ToUpper() == "Y")
                {
                    if (_dbService.DeleteEmployee(id))
                    {
                        Console.WriteLine("\n✓ Đã xóa nhân viên thành công!");
                    }
                    else
                    {
                        Console.WriteLine("\n✗ Xóa thất bại!");
                    }
                }
                else
                {
                    Console.WriteLine("\n✗ Đã hủy thao tác xóa.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Lỗi: {ex.Message}");
            }
        }

        static void ExportMenu()
        {
            Console.Clear();
            Console.WriteLine("=== XUẤT DỮ LIỆU ===\n");
            Console.WriteLine("1. Xuất file TEXT (.txt)");
            Console.WriteLine("2. Xuất file CSV (.csv)");
            Console.WriteLine("3. Xuất file JSON (.json)");
            Console.WriteLine("4. Xuất file XML (.xml)");
            Console.WriteLine("5. Xuất tất cả định dạng");
            Console.Write("\nNhập lựa chọn: ");

            var employees = _dbService.GetAllEmployees();
            if (employees.Count == 0)
            {
                Console.WriteLine("\nKhông có dữ liệu để xuất!");
                return;
            }

            string? choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    _displayService.ExportToText(employees);
                    break;
                case "2":
                    _displayService.ExportToCSV(employees);
                    break;
                case "3":
                    _displayService.ExportToJSON(employees);
                    break;
                case "4":
                    _displayService.ExportToXML(employees);
                    break;
                case "5":
                    _displayService.ExportAll(employees);
                    break;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    break;
            }
        }

        static void SearchEmployee()
        {
            Console.Clear();
            Console.WriteLine("=== TÌM KIẾM NHÂN VIÊN ===\n");

            Console.Write("Nhập từ khóa tìm kiếm (ID/Name): ");
            string keyword = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(keyword))
            {
                Console.WriteLine("Từ khóa không hợp lệ!");
                return;
            }

            var allEmployees = _dbService.GetAllEmployees();
            var results = allEmployees.Where(e =>
                e.Id.ToString().Contains(keyword) ||
                e.FirstName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                e.LastName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            Console.WriteLine($"\nKết quả tìm kiếm cho '{keyword}':");
            _displayService.DisplayEmployeesTable(results);
        }

        static void SortMenu()
        {
            Console.Clear();
            Console.WriteLine("=== SẮP XẾP DANH SÁCH ===\n");
            Console.WriteLine("1. Sắp xếp theo ID");
            Console.WriteLine("2. Sắp xếp theo First Name");
            Console.WriteLine("3. Sắp xếp theo Last Name");
            Console.WriteLine("4. Sắp xếp theo Salary");
            Console.Write("\nNhập lựa chọn: ");

            string? choice = Console.ReadLine();
            var employees = _dbService.GetAllEmployees();

            List<Employee> sortedList;

            switch (choice)
            {
                case "1":
                    sortedList = employees.OrderBy(e => e.Id).ToList();
                    Console.WriteLine("\n✓ Đã sắp xếp theo ID:");
                    break;
                case "2":
                    sortedList = employees.OrderBy(e => e.FirstName).ToList();
                    Console.WriteLine("\n✓ Đã sắp xếp theo First Name:");
                    break;
                case "3":
                    sortedList = employees.OrderBy(e => e.LastName).ToList();
                    Console.WriteLine("\n✓ Đã sắp xếp theo Last Name:");
                    break;
                case "4":
                    sortedList = employees.OrderBy(e => e.Salary).ToList();
                    Console.WriteLine("\n✓ Đã sắp xếp theo Salary:");
                    break;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    return;
            }

            _displayService.DisplayEmployeesTable(sortedList);
        }

        static void AddMultipleEmployees()
        {
            Console.Clear();
            Console.WriteLine("=== THÊM NHIỀU NHÂN VIÊN (WHILE LOOP) ===\n");

            bool continueAdding = true;
            int count = 0;

            while (continueAdding)
            {
                Console.WriteLine($"\n--- Nhân viên #{count + 1} ---");

                Console.Write("Nhập First Name: ");
                string firstName = Console.ReadLine() ?? "";

                Console.Write("Nhập Last Name: ");
                string lastName = Console.ReadLine() ?? "";

                Console.Write("Nhập Salary: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal salary) || salary <= 0)
                {
                    Console.WriteLine("✗ Lương không hợp lệ! Bỏ qua nhân viên này.");
                }
                else
                {
                    var employee = new Employee(0, firstName, lastName, salary);
                    int id = _dbService.CreateEmployee(employee);
                    Console.WriteLine($"✓ Đã thêm nhân viên với ID: {id}");
                    count++;
                }

                Console.Write("\nBạn có muốn thêm nhân viên tiếp theo? (Y/N): ");
                continueAdding = Console.ReadLine()?.ToUpper() == "Y";
            }

            Console.WriteLine($"\n✓ Đã thêm tổng cộng {count} nhân viên.");
        }

        static void GenerateRandomEmployees()
        {
            Console.Clear();
            Console.WriteLine("=== TẠO DỮ LIỆU NGẪU NHIÊN ===\n");

            Console.Write("Nhập số lượng nhân viên cần tạo (10-100): ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count < 10 || count > 100)
            {
                Console.WriteLine("✗ Số lượng không hợp lệ! Phải từ 10-100.");
                return;
            }

            var random = new Random();
            string[] firstNames = { "Nguyen", "Tran", "Le", "Pham", "Hoang", "Vu", "Do", "Dang", "Bui", "Ngo" };
            string[] lastNames = { "Van A", "Thi B", "Van C", "Thi D", "Van E", "Thi F", "Van G", "Thi H", "Van I", "Thi K" };

            Console.WriteLine($"\nĐang tạo {count} nhân viên...");

            for (int i = 0; i < count; i++)
            {
                string firstName = firstNames[random.Next(firstNames.Length)];
                string lastName = lastNames[random.Next(lastNames.Length)] + " " + random.Next(1, 1000);
                decimal salary = random.Next(10000000, 50000000);

                var employee = new Employee(0, firstName, lastName, salary);
                _dbService.CreateEmployee(employee);

                if ((i + 1) % 10 == 0)
                {
                    Console.Write(".");
                }
            }

            Console.WriteLine($"\n\n✓ Đã tạo {count} nhân viên ngẫu nhiên thành công!");
        }
    }
}
