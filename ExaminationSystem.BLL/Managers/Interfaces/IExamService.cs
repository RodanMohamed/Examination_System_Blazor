using ExaminationSystem.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.BLL
{
    public interface IExamService
    {
        Task<IEnumerable<Exam>> GetAllExamsAsync();
        Task<Exam?> GetExamByIdAsync(int id);
        Task<Exam?> GetExamWithQuestionsAsync(int id);
        //Task<IEnumerable<Exam>> GetActiveExamsAsync();
        void CreateExam(Exam exam);
        void UpdateExam(int id, string title, string description,
                        decimal passingScore, int durationMinutes,
                        DateTime? startDate, DateTime? endDate);
        void DeleteExam(int id);
    }
}
