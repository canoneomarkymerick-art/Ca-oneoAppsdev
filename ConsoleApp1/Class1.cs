using System;
using System.IO;

namespace StudentConsultationLogs.Services
{
    public static class AuditLogger
    {
        private static readonly string logPath = "Data/audit.log";

        public static void Log(string action, string details)
        {
            try
            {
                string message = $"{DateTime.Now:u} | {action} | {details}";
                File.AppendAllText(logPath, message + Environment.NewLine);
            }
            catch
            {
                Console.WriteLine("Failed to write audit log.");
            }
        }
    }
}