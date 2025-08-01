using System;

namespace InternManagementSystem.Models
{
    public class SavedReport
    {
        public Guid Id { get; set; }

        public string ReportName { get; set; }

        public string FileName { get; set; }     

        public string FileType { get; set; }

        public DateTime GeneratedAt { get; set; }
    }
}
