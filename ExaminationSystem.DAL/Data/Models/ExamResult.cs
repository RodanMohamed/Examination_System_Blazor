using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL { 
    public class ExamResult : IAuditableEntity
    {
        public int Id { get; set; }
        public decimal Score { get; set; }
        public decimal TotalScore { get; set; }
        public bool IsPassed { get; set; }
        public DateTime StartedAt { get; set; } 
        public DateTime? SubmittedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;

        public int StudentId { get; set; }
        public int ExamId { get; set; }
        public virtual Exam Exam { get; set; } = null!;
        public virtual Student Student { get; set; } = null!;

        public virtual ICollection<StudentAnswer> StudentAnswers { get; set; }
            = new HashSet<StudentAnswer>();

    }
}
