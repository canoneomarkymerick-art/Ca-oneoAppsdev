using System;

namespace StudentConsultationLogs.Services
{
    public static class ValidationService
    {
        public static bool ValidateName(string name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }

        public static bool ValidateStudentId(string id)
        {
            return !string.IsNullOrWhiteSpace(id);
        }

        public static bool ValidateCourse(string course)
        {
            return !string.IsNullOrWhiteSpace(course);
        }

        public static bool ValidateConcern(string concern)
        {
            return !string.IsNullOrWhiteSpace(concern);
        }

        public static bool ValidateDate(DateTime date)
        {
            return date <= DateTime.Now;
        }
    }
}