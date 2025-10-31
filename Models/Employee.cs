using System;

namespace EmployeeManagement.Models
{
    /// <summary>
    /// Lớp đặc tả thông tin nhân viên
    /// </summary>
    public class Employee : IEquatable<Employee>
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public decimal Salary { get; set; }

        /// <summary>
        /// Lương hàng năm (Annual Salary)
        /// </summary>
        public decimal AnnualSalary => Salary * 12;

        /// <summary>
        /// Lương sau khi tăng 10% (Raised Salary)
        /// </summary>
        public decimal RaisedSalary => Salary * 1.10m;

        public Employee()
        {
        }

        public Employee(int id, string firstName, string lastName, decimal salary)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Salary = salary;
        }

        /// <summary>
        /// Kiểm tra trùng thông tin (theo ID)
        /// </summary>
        public bool Equals(Employee? other)
        {
            if (other == null) return false;
            return this.Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Employee);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {FirstName} {LastName}, Salary: {Salary:C}";
        }
    }
}
