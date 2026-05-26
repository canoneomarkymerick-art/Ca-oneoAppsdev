using StudentConsultationLogs.Models;
using StudentConsultationLogs.Services;
using System;
using System.Linq;

namespace StudentConsultationLogs
{
    internal class Program
    {
        static FileRepository repo = new FileRepository();

        static void Main(string[] args)
        {
            repo.InitializeStorage();

            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== STUDENT CONSULTATION LOGS =====");
                Console.WriteLine("1. Initialize Storage");
                Console.WriteLine("2. Add Record");
                Console.WriteLine("3. View Records");
                Console.WriteLine("4. Search Records");
                Console.WriteLine("5. Update Record");
                Console.WriteLine("6. Soft Delete Record");
                Console.WriteLine("7. Hard Delete Record");
                Console.WriteLine("8. Generate Report");
                Console.WriteLine("0. Exit");

                Console.Write("\nChoose: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        InitializeStorage();
                        break;

                    case "2":
                        AddRecord();
                        break;

                    case "3":
                        ViewRecords();
                        break;

                    case "4":
                        SearchRecords();
                        break;

                    case "5":
                        UpdateRecord();
                        break;

                    case "6":
                        SoftDeleteRecord();
                        break;

                    case "7":
                        HardDeleteRecord();
                        break;

                    case "8":
                        GenerateReport();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
        }

        static void InitializeStorage()
        {
            repo.InitializeStorage();

            Console.WriteLine("Storage initialized.");

            AuditLogger.Log("INIT", "Storage initialized.");

            Pause();
        }

        static void AddRecord()
        {
            try
            {
                ConsultationRecord record = new ConsultationRecord();

                Console.Write("Student Name: ");
                record.StudentName = Console.ReadLine() ?? "";

                Console.Write("Student ID: ");
                record.StudentId = Console.ReadLine() ?? "";

                Console.Write("Course: ");
                record.Course = Console.ReadLine() ?? "";

                Console.Write("Concern: ");
                record.Concern = Console.ReadLine() ?? "";

                Console.Write("Consultation Date (yyyy-mm-dd): ");

                if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
                {
                    Console.WriteLine("Invalid date.");
                    Pause();
                    return;
                }

                record.ConsultationDate = date;

                if (!ValidationService.ValidateName(record.StudentName) ||
                    !ValidationService.ValidateStudentId(record.StudentId) ||
                    !ValidationService.ValidateCourse(record.Course) ||
                    !ValidationService.ValidateConcern(record.Concern) ||
                    !ValidationService.ValidateDate(record.ConsultationDate))
                {
                    Console.WriteLine("Validation failed.");
                    Pause();
                    return;
                }

                record.RecordId = Guid.NewGuid().ToString();

                record.CreatedAt = DateTime.Now;

                record.UpdatedAt = DateTime.Now;

                record.IsActive = true;

                record.Checksum = repo.GenerateChecksum(record);

                repo.Add(record);

                AuditLogger.Log("ADD", $"Added record {record.RecordId}");

                Console.WriteLine("\nRecord added successfully.");
            }
            catch (Exception ex)
            {
                AuditLogger.Log("ERROR", ex.Message);

                Console.WriteLine("Error adding record.");
            }

            Pause();
        }

        static void ViewRecords()
        {
            try
            {
                var records = repo.GetAll()
                    .Where(r => r.IsActive);

                Console.WriteLine("\n===== ACTIVE RECORDS =====");

                if (!records.Any())
                {
                    Console.WriteLine("No active records found.");
                    Pause();
                    return;
                }

                foreach (var r in records)
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine($"Record ID : {r.RecordId}");
                    Console.WriteLine($"Name      : {r.StudentName}");
                    Console.WriteLine($"Student ID: {r.StudentId}");
                    Console.WriteLine($"Course    : {r.Course}");
                    Console.WriteLine($"Concern   : {r.Concern}");
                    Console.WriteLine($"Date      : {r.ConsultationDate:yyyy-MM-dd}");
                    Console.WriteLine($"CreatedAt : {r.CreatedAt}");
                    Console.WriteLine($"UpdatedAt : {r.UpdatedAt}");
                    Console.WriteLine($"Active    : {r.IsActive}");
                    Console.WriteLine("-----------------------------------");
                }

                AuditLogger.Log("READ", "Viewed records.");
            }
            catch (Exception ex)
            {
                AuditLogger.Log("ERROR", ex.Message);

                Console.WriteLine("Error viewing records.");
            }

            Pause();
        }

        static void SearchRecords()
        {
            try
            {
                Console.Write("Enter course to search: ");

                string search = Console.ReadLine() ?? "";

                var results = repo.GetAll()
                    .Where(r =>
                        r.IsActive &&
                        r.Course.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase));

                Console.WriteLine("\n===== SEARCH RESULTS =====");

                if (!results.Any())
                {
                    Console.WriteLine("No matching records found.");
                    Pause();
                    return;
                }

                foreach (var r in results)
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine($"Record ID : {r.RecordId}");
                    Console.WriteLine($"Name      : {r.StudentName}");
                    Console.WriteLine($"Course    : {r.Course}");
                    Console.WriteLine($"Concern   : {r.Concern}");
                    Console.WriteLine("-----------------------------------");
                }

                AuditLogger.Log("READ", $"Search by course: {search}");
            }
            catch (Exception ex)
            {
                AuditLogger.Log("ERROR", ex.Message);

                Console.WriteLine("Search error.");
            }

            Pause();
        }

        static void UpdateRecord()
        {
            try
            {
                var records = repo.GetAll();

                Console.Write("Enter Record ID: ");

                string id = Console.ReadLine() ?? "";

                var record = records.FirstOrDefault(r => r.RecordId == id);

                if (record == null)
                {
                    Console.WriteLine("Record not found.");
                    Pause();
                    return;
                }

                Console.Write("New Student Name: ");
                record.StudentName = Console.ReadLine() ?? "";

                Console.Write("New Course: ");
                record.Course = Console.ReadLine() ?? "";

                Console.Write("New Concern: ");
                record.Concern = Console.ReadLine() ?? "";

                record.UpdatedAt = DateTime.Now;

                record.Checksum = repo.GenerateChecksum(record);

                repo.SaveAll(records);

                AuditLogger.Log("UPDATE", $"Updated {id}");

                Console.WriteLine("Record updated successfully.");
            }
            catch (Exception ex)
            {
                AuditLogger.Log("ERROR", ex.Message);

                Console.WriteLine("Update error.");
            }

            Pause();
        }

        static void SoftDeleteRecord()
        {
            try
            {
                var records = repo.GetAll();

                Console.Write("Enter Record ID: ");

                string id = Console.ReadLine() ?? "";

                var record = records.FirstOrDefault(r => r.RecordId == id);

                if (record == null)
                {
                    Console.WriteLine("Record not found.");
                    Pause();
                    return;
                }

                record.IsActive = false;

                record.UpdatedAt = DateTime.Now;

                repo.SaveAll(records);

                AuditLogger.Log("DELETE", $"Soft deleted {id}");

                Console.WriteLine("Record soft deleted.");
            }
            catch (Exception ex)
            {
                AuditLogger.Log("ERROR", ex.Message);

                Console.WriteLine("Delete error.");
            }

            Pause();
        }

        static void HardDeleteRecord()
        {
            try
            {
                var records = repo.GetAll();

                Console.Write("Enter Record ID: ");

                string id = Console.ReadLine() ?? "";

                int removed = records.RemoveAll(r => r.RecordId == id);

                if (removed == 0)
                {
                    Console.WriteLine("Record not found.");
                    Pause();
                    return;
                }

                repo.SaveAll(records);

                AuditLogger.Log("DELETE", $"Hard deleted {id}");

                Console.WriteLine("Record permanently deleted.");
            }
            catch (Exception ex)
            {
                AuditLogger.Log("ERROR", ex.Message);

                Console.WriteLine("Hard delete error.");
            }

            Pause();
        }

        static void GenerateReport()
        {
            try
            {
                var records = repo.GetAll();

                Console.WriteLine("\n===== REPORT =====");

                Console.WriteLine($"Total Records  : {records.Count}");

                Console.WriteLine(
                    $"Active Records : {records.Count(r => r.IsActive)}");

                Console.WriteLine(
                    $"Inactive Records : {records.Count(r => !r.IsActive)}");

                var commonCourse = records
                    .GroupBy(r => r.Course)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault();

                if (commonCourse != null)
                {
                    Console.WriteLine(
                        $"Most Common Course : {commonCourse.Key}");
                }

                AuditLogger.Log("REPORT", "Generated report.");
            }
            catch (Exception ex)
            {
                AuditLogger.Log("ERROR", ex.Message);

                Console.WriteLine("Report generation error.");
            }

            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}