using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public QuestionType QuestionType { get; set; }

        public int OrderIndex { get; set; }
        public int Points { get; set; }
        public string? CorrectAnswer { get; set; }

        public int ExamId { get; set; }
        public virtual Exam Exam { get; set; } = null!;
        public virtual ICollection<Choice> Choices { get; set; }
            = new HashSet<Choice>();

        public virtual ICollection<StudentAnswer> StudentAnswers { get; set; }
            = new HashSet<StudentAnswer>();


    }
}
