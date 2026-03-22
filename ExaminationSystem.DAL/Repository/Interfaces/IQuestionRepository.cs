using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL.Repository.Interfaces
{
    public interface IQuestionRepository : IGenericRepository<Question>
    {
        Task<IEnumerable<Question>> GetQuestionsByExamIdAsync(int examId);
        Task<Question?> GetQuestionWithChoicesAsync(int questionId);
    }
}
