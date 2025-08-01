using System;

namespace InternManagementSystem.Models
{
    public class AttendanceReport
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public byte[] ReportData { get; set; } = Array.Empty<byte>();
        public DateTime GeneratedAt { get; set; }
    }
}
