-- =============================================
-- Employee Management System - Database Schema
-- DBMS: SQLite
-- =============================================

-- Tạo bảng Employees
CREATE TABLE IF NOT EXISTS Employees (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Salary REAL NOT NULL CHECK(Salary > 0)
);

-- Index để tăng tốc tìm kiếm
CREATE INDEX IF NOT EXISTS idx_employees_firstname ON Employees(FirstName);
CREATE INDEX IF NOT EXISTS idx_employees_lastname ON Employees(LastName);
CREATE INDEX IF NOT EXISTS idx_employees_salary ON Employees(Salary);

-- =============================================
-- Sample Data - Dữ liệu mẫu
-- =============================================

-- Xóa dữ liệu cũ (nếu cần reset)
-- DELETE FROM Employees;

-- Thêm 10 nhân viên mẫu
INSERT INTO Employees (FirstName, LastName, Salary) VALUES
('Nguyen', 'Van A', 15000000),
('Tran', 'Thi B', 18000000),
('Le', 'Van C', 22000000),
('Pham', 'Thi D', 20000000),
('Hoang', 'Van E', 25000000),
('Vu', 'Thi F', 17000000),
('Do', 'Van G', 19000000),
('Nguyen', 'Thi H', 21000000),
('Truong', 'Van I', 23000000),
('Dang', 'Thi K', 16000000);

-- =============================================
-- Useful Queries - Các câu truy vấn hữu ích
-- =============================================

-- 1. Xem tất cả nhân viên
SELECT * FROM Employees;

-- 2. Xem nhân viên với lương hàng năm và lương tăng
SELECT 
    Id,
    FirstName,
    LastName,
    Salary,
    Salary * 12 AS AnnualSalary,
    Salary * 1.10 AS RaisedSalary
FROM Employees;

-- 3. Sắp xếp theo lương giảm dần
SELECT * FROM Employees ORDER BY Salary DESC;

-- 4. Tìm nhân viên có lương cao nhất
SELECT * FROM Employees ORDER BY Salary DESC LIMIT 1;

-- 5. Tìm nhân viên có lương thấp nhất
SELECT * FROM Employees ORDER BY Salary ASC LIMIT 1;

-- 6. Lương trung bình
SELECT AVG(Salary) AS AverageSalary FROM Employees;

-- 7. Tổng lương phải trả hàng tháng
SELECT SUM(Salary) AS TotalMonthlySalary FROM Employees;

-- 8. Đếm số nhân viên
SELECT COUNT(*) AS TotalEmployees FROM Employees;

-- 9. Tìm kiếm theo tên
SELECT * FROM Employees WHERE FirstName LIKE '%Nguyen%';

-- 10. Nhân viên có lương từ 18M đến 22M
SELECT * FROM Employees WHERE Salary BETWEEN 18000000 AND 22000000;

-- 11. Nhóm theo FirstName và đếm
SELECT FirstName, COUNT(*) AS Count 
FROM Employees 
GROUP BY FirstName
HAVING Count > 1;

-- 12. Top 5 nhân viên lương cao nhất
SELECT * FROM Employees ORDER BY Salary DESC LIMIT 5;

-- =============================================
-- CRUD Operations
-- =============================================

-- CREATE - Thêm nhân viên mới
INSERT INTO Employees (FirstName, LastName, Salary)
VALUES ('New', 'Employee', 20000000);

-- READ - Đọc thông tin nhân viên
SELECT * FROM Employees WHERE Id = 1;

-- UPDATE - Cập nhật thông tin
UPDATE Employees
SET FirstName = 'Updated', LastName = 'Name', Salary = 25000000
WHERE Id = 1;

-- DELETE - Xóa nhân viên
DELETE FROM Employees WHERE Id = 1;

-- =============================================
-- Backup & Restore
-- =============================================

-- Backup database (command line)
-- .backup employees_backup.db

-- Restore database (command line)
-- .restore employees_backup.db

-- =============================================
-- Drop Table (nếu cần xóa hoàn toàn)
-- =============================================
-- DROP TABLE IF EXISTS Employees;
