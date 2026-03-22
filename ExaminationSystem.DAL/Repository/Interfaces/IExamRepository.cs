using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL.Repository.Interfaces
{
    public interface IExamRepository : IGenericRepository<Exam>
    {
        Task<Exam?> GetExamWithQuestionsAsync(int examId);
  
    }
}
