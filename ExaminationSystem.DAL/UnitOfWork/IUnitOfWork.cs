using ExaminationSystem.DAL.Repository.Interfaces;
using System;
using System.Collections.Generic;

namespace ExaminationSystem.DAL
{
    public interface IUnitOfWork : IDisposable
    {
        IExamRepository Exams { get; }
        IQuestionRepository Questions { get; }
        IStudentRepository Students { get; }
        IExamResultRepository ExamResults { get; }
        IGenericRepository<Choice> Choices { get; }
        IGenericRepository<StudentAnswer> StudentAnswers { get; }
        int Complete();
    }

}
