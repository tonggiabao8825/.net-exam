using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    /// <summary>
    /// Lớp demo các kiểu Collection khác nhau
    /// </summary>
    public class CollectionService
    {
        /// <summary>
        /// Demo sử dụng LinkedList<Employee>
        /// LinkedList phù hợp khi cần thêm/xóa nhiều ở đầu hoặc giữa danh sách
        /// </summary>
        public LinkedList<Employee> ToLinkedList(List<Employee> employees)
        {
            var linkedList = new LinkedList<Employee>();
            
            foreach (var emp in employees)
            {
                linkedList.AddLast(emp);
            }
            
            Console.WriteLine($"✓ Đã chuyển đổi sang LinkedList với {linkedList.Count} phần tử");
            return linkedList;
        }

        /// <summary>
        /// Demo sử dụng HashSet<Employee>
        /// HashSet tự động loại bỏ trùng lặp dựa trên Equals() và GetHashCode()
        /// </summary>
        public HashSet<Employee> ToHashSet(List<Employee> employees)
        {
            var hashSet = new HashSet<Employee>(employees);
            
            Console.WriteLine($"✓ Đã chuyển đổi sang HashSet với {hashSet.Count} phần tử (tự động loại trùng)");
            return hashSet;
        }

        /// <summary>
        /// Demo thao tác với LinkedList
        /// </summary>
        public void DemoLinkedList(LinkedList<Employee> linkedList)
        {
            Console.WriteLine("\n=== DEMO LINKEDLIST ===");
            Console.WriteLine($"Số phần tử: {linkedList.Count}");
            
            if (linkedList.Count > 0)
            {
                Console.WriteLine($"Phần tử đầu: {linkedList.First?.Value}");
                Console.WriteLine($"Phần tử cuối: {linkedList.Last?.Value}");
            }

            // Thêm vào đầu
            var newEmp = new Employee(0, "LinkedList", "Test", 30000000);
            linkedList.AddFirst(newEmp);
            Console.WriteLine($"✓ Đã thêm vào đầu: {newEmp}");

            // Duyệt LinkedList
            Console.WriteLine("\nDuyệt LinkedList:");
            int count = 0;
            foreach (var emp in linkedList)
            {
                Console.WriteLine($"  {++count}. {emp}");
                if (count >= 5) // Chỉ hiển thị 5 phần tử đầu
                {
                    Console.WriteLine($"  ... và {linkedList.Count - 5} phần tử khác");
                    break;
                }
            }
        }

        /// <summary>
        /// Demo thao tác với HashSet
        /// </summary>
        public void DemoHashSet(HashSet<Employee> hashSet)
        {
            Console.WriteLine("\n=== DEMO HASHSET ===");
            Console.WriteLine($"Số phần tử: {hashSet.Count}");

            // Thử thêm trùng
            var existingEmp = hashSet.FirstOrDefault();
            if (existingEmp != null)
            {
                var duplicate = new Employee(existingEmp.Id, existingEmp.FirstName, 
                                           existingEmp.LastName, existingEmp.Salary);
                bool added = hashSet.Add(duplicate);
                Console.WriteLine($"Thử thêm trùng ID {duplicate.Id}: {(added ? "Thành công" : "Bị từ chối (đã tồn tại)")}");
            }

            // Tìm kiếm nhanh
            if (existingEmp != null)
            {
                bool contains = hashSet.Contains(existingEmp);
                Console.WriteLine($"Tìm kiếm employee ID {existingEmp.Id}: {(contains ? "Tìm thấy" : "Không tìm thấy")}");
            }

            // Duyệt HashSet
            Console.WriteLine("\nDuyệt HashSet (không đảm bảo thứ tự):");
            int count = 0;
            foreach (var emp in hashSet)
            {
                Console.WriteLine($"  {++count}. {emp}");
                if (count >= 5)
                {
                    Console.WriteLine($"  ... và {hashSet.Count - 5} phần tử khác");
                    break;
                }
            }
        }

        /// <summary>
        /// So sánh hiệu năng giữa List, LinkedList, HashSet
        /// </summary>
        public void ComparePerformance(List<Employee> employees)
        {
            Console.WriteLine("\n=== SO SÁNH HIỆU NĂNG ===\n");

            // Test với List
            var list = new List<Employee>(employees);
            var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 1000; i++)
            {
                list.Add(new Employee(i + 10000, "Test", "User", 15000000));
            }
            sw.Stop();
            Console.WriteLine($"List - Thêm 1000 phần tử: {sw.ElapsedMilliseconds} ms");

            // Test với LinkedList
            var linkedList = new LinkedList<Employee>(employees);
            sw.Restart();
            for (int i = 0; i < 1000; i++)
            {
                linkedList.AddLast(new Employee(i + 10000, "Test", "User", 15000000));
            }
            sw.Stop();
            Console.WriteLine($"LinkedList - Thêm 1000 phần tử: {sw.ElapsedMilliseconds} ms");

            // Test với HashSet
            var hashSet = new HashSet<Employee>(employees);
            sw.Restart();
            for (int i = 0; i < 1000; i++)
            {
                hashSet.Add(new Employee(i + 10000, "Test", "User", 15000000));
            }
            sw.Stop();
            Console.WriteLine($"HashSet - Thêm 1000 phần tử: {sw.ElapsedMilliseconds} ms");

            Console.WriteLine("\n📊 Kết luận:");
            Console.WriteLine("- List: Tốt cho truy cập ngẫu nhiên và duyệt tuần tự");
            Console.WriteLine("- LinkedList: Tốt cho thêm/xóa ở đầu/giữa");
            Console.WriteLine("- HashSet: Tốt cho kiểm tra tồn tại và loại bỏ trùng lặp");
        }
    }
}
