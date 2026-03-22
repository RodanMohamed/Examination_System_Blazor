using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL
{
    public class Student : IAuditableEntity
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string StudentCode { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;

        public virtual ICollection<ExamResult> ExamResults { get; set; }
            = new HashSet<ExamResult>();

    }
}
