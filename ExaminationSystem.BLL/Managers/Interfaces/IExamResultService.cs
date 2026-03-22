using ExaminationSystem.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.BLL
{
    public interface IExamResultService
    {
        Task<IEnumerable<ExamResult>> GetResultsByStudentIdAsync(int studentId);
        Task<IEnumerable<ExamResult>> GetResultsByExamIdAsync(int examId);
        Task<ExamResult?> GetResultWithAnswersAsync(int resultId);
        Task<bool> HasStudentTakenExamAsync(int studentId, int examId);
        int CreateResult(ExamResult result);
    }
}
