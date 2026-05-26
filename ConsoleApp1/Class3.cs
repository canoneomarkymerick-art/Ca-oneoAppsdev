using StudentConsultationLogs.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace StudentConsultationLogs.Services
{
    public class FileRepository
    {
        private readonly string filePath = "Data/consultations.jsonl";

        public void InitializeStorage()
        {
            if (!Directory.Exists("Data"))
            {
                Directory.CreateDirectory("Data");
            }

            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }

            if (!File.Exists("Data/audit.log"))
            {
                File.Create("Data/audit.log").Close();
            }
        }

        public List<ConsultationRecord> GetAll()
        {
            List<ConsultationRecord> records = new();

            try
            {
                var lines = File.ReadAllLines(filePath);

                foreach (var line in lines)
                {
                    try
                    {
                        var record = JsonSerializer.Deserialize<ConsultationRecord>(line);

                        if (record != null)
                        {
                            records.Add(record);
                        }
                    }
                    catch
                    {
                        AuditLogger.Log("ERROR", "Malformed record skipped.");
                    }
                }
            }
            catch (Exception ex)
            {
                AuditLogger.Log("ERROR", ex.Message);
            }

            return records;
        }

        public void SaveAll(List<ConsultationRecord> records)
        {
            var lines = records.Select(r => JsonSerializer.Serialize(r));
            File.WriteAllLines(filePath, lines);
        }

        public void Add(ConsultationRecord record)
        {
            File.AppendAllText(
                filePath,
                JsonSerializer.Serialize(record) + Environment.NewLine
            );
        }

        public string GenerateChecksum(ConsultationRecord record)
        {
            string raw =
                $"{record.RecordId}" +
                $"{record.StudentName}" +
                $"{record.StudentId}" +
                $"{record.Course}" +
                $"{record.Concern}" +
                $"{record.ConsultationDate}";

            using SHA256 sha = SHA256.Create();

            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));

            return Convert.ToHexString(bytes);
        }
    }
}