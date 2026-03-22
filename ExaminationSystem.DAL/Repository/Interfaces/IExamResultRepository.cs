using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL.Repository.Interfaces
{
    public interface IExamResultRepository : IGenericRepository<ExamResult>
    {
        Task<IEnumerable<ExamResult>> GetResultsByStudentIdAsync(int studentId);
        Task<IEnumerable<ExamResult>> GetResultsByExamIdAsync(int examId);
        Task<ExamResult?> GetResultWithAnswersAsync(int resultId);
        Task<bool> HasStudentTakenExamAsync(int studentId, int examId);
    }
}
