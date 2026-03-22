using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL
{
    public class StudentAnswer
    {
        public int Id { get; set; }
        public string? TextAnswer { get; set; }
        public bool IsCorrect { get; set; }
        public decimal PointsAwarded { get; set; }
        public int ExamResultId { get; set; }
        public virtual ExamResult ExamResult { get; set; } = null!;

        public int QuestionId { get; set; }
        public virtual Question Question { get; set; } = null!;

        public int? ChoiceId { get; set; }
        public virtual Choice? Choice { get; set; }
    }
}
