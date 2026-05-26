using StudentConsultationLogs.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentConsultationLogs.Services
{
    public static class ReportGenerator
    {
        public static void Generate(List<ConsultationRecord> records)
        {
            Console.WriteLine("\n===== REPORT =====");

            int total = records.Count;
            int active = records.Count(r => r.IsActive);
            int deleted = records.Count(r => !r.IsActive);

            var commonCourse = records
                .GroupBy(r => r.Course)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            Console.WriteLine($"Total Records: {total}");
            Console.WriteLine($"Active Records: {active}");
            Console.WriteLine($"Deleted Records: {deleted}");

            if (commonCourse != null)
            {
                Console.WriteLine(
                    $"Most Common Course: {commonCourse.Key} ({commonCourse.Count()})"
                );
            }

            AuditLogger.Log("REPORT", "Generated consultation report.");
        }
    }
}