using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL
{
    public class Exam : IAuditableEntity
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public decimal PassingScore { get; set; }
        public int DurationMinutes { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;

        public virtual ICollection<Question> Questions { get; set; }
            = new HashSet<Question>();

        // one per student attempt
        public virtual ICollection<ExamResult> ExamResults { get; set; }
            = new HashSet<ExamResult>();
    }
}
