using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Newtonsoft.Json;
using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    /// <summary>
    /// Lớp hiển thị và xuất dữ liệu nhân viên
    /// </summary>
    public class DisplayService
    {
        /// <summary>
        /// Hiển thị danh sách nhân viên dưới dạng bảng trên Console
        /// </summary>
        public void DisplayEmployeesTable(List<Employee> employees)
        {
            if (employees == null || employees.Count == 0)
            {
                Console.WriteLine("Không có nhân viên nào trong hệ thống.");
                return;
            }

            // Header
            Console.WriteLine("\n" + new string('=', 120));
            Console.WriteLine($"{"ID",-5} | {"First Name",-20} | {"Last Name",-20} | {"Salary",-15} | {"Annual Salary",-15} | {"Raised Salary",-15}");
            Console.WriteLine(new string('=', 120));

            // Data rows
            foreach (var emp in employees)
            {
                Console.WriteLine($"{emp.Id,-5} | {emp.FirstName,-20} | {emp.LastName,-20} | {emp.Salary,-15:N2} | {emp.AnnualSalary,-15:N2} | {emp.RaisedSalary,-15:N2}");
            }

            Console.WriteLine(new string('=', 120));
            Console.WriteLine($"Tổng số nhân viên: {employees.Count}\n");
        }

        /// <summary>
        /// Xuất danh sách nhân viên ra file TEXT
        /// </summary>
        public void ExportToText(List<Employee> employees, string filePath = "Exports/employees.txt")
        {
            var sb = new StringBuilder();
            sb.AppendLine("DANH SÁCH NHÂN VIÊN");
            sb.AppendLine(new string('=', 120));
            sb.AppendLine($"{"ID",-5} | {"First Name",-20} | {"Last Name",-20} | {"Salary",-15} | {"Annual Salary",-15} | {"Raised Salary",-15}");
            sb.AppendLine(new string('=', 120));

            foreach (var emp in employees)
            {
                sb.AppendLine($"{emp.Id,-5} | {emp.FirstName,-20} | {emp.LastName,-20} | {emp.Salary,-15:N2} | {emp.AnnualSalary,-15:N2} | {emp.RaisedSalary,-15:N2}");
            }

            sb.AppendLine(new string('=', 120));
            sb.AppendLine($"Tổng số nhân viên: {employees.Count}");
            sb.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"✓ Đã xuất file TEXT: {filePath}");
        }

        /// <summary>
        /// Xuất danh sách nhân viên ra file CSV
        /// </summary>
        public void ExportToCSV(List<Employee> employees, string filePath = "Exports/employees.csv")
        {
            var sb = new StringBuilder();
            sb.AppendLine("ID,FirstName,LastName,Salary,AnnualSalary,RaisedSalary");

            foreach (var emp in employees)
            {
                sb.AppendLine($"{emp.Id},{emp.FirstName},{emp.LastName},{emp.Salary},{emp.AnnualSalary},{emp.RaisedSalary}");
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"✓ Đã xuất file CSV: {filePath}");
        }

        /// <summary>
        /// Xuất danh sách nhân viên ra file JSON
        /// </summary>
        public void ExportToJSON(List<Employee> employees, string filePath = "Exports/employees.json")
        {
            var json = JsonConvert.SerializeObject(employees.Select(e => new
            {
                e.Id,
                e.FirstName,
                e.LastName,
                e.Salary,
                e.AnnualSalary,
                e.RaisedSalary
            }), Formatting.Indented);

            File.WriteAllText(filePath, json, Encoding.UTF8);
            Console.WriteLine($"✓ Đã xuất file JSON: {filePath}");
        }

        /// <summary>
        /// Xuất danh sách nhân viên ra file XML
        /// </summary>
        public void ExportToXML(List<Employee> employees, string filePath = "Exports/employees.xml")
        {
            var xml = new XElement("Employees",
                employees.Select(e => new XElement("Employee",
                    new XElement("Id", e.Id),
                    new XElement("FirstName", e.FirstName),
                    new XElement("LastName", e.LastName),
                    new XElement("Salary", e.Salary),
                    new XElement("AnnualSalary", e.AnnualSalary),
                    new XElement("RaisedSalary", e.RaisedSalary)
                ))
            );

            xml.Save(filePath);
            Console.WriteLine($"✓ Đã xuất file XML: {filePath}");
        }

        /// <summary>
        /// Xuất tất cả các định dạng
        /// </summary>
        public void ExportAll(List<Employee> employees)
        {
            ExportToText(employees);
            ExportToCSV(employees);
            ExportToJSON(employees);
            ExportToXML(employees);
            Console.WriteLine("\n✓ Đã xuất tất cả các định dạng file!");
        }
    }
}
