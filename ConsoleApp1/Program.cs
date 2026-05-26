using System;

namespace StudentConsultationLogs.Models
{
    public class ConsultationRecord
    {
        public string RecordId { get; set; } = "";

        public string StudentName { get; set; } = "";

        public string StudentId { get; set; } = "";

        public string Course { get; set; } = "";

        public string Concern { get; set; } = "";

        public DateTime ConsultationDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsActive { get; set; }

        public string Checksum { get; set; } = "";
    }
}