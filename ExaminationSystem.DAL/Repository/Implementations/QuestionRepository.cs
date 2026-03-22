using ExaminationSystem.DAL.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL.Repository.Implementations
{
    public class QuestionRepository : GenericRepository<Question>, IQuestionRepository
    {
        public QuestionRepository(DbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Question>> GetQuestionsByExamIdAsync(int examId)
        {
            return await _dbSet
                .Where(q => q.ExamId == examId)
                .OrderBy(q => q.OrderIndex)
                .Include(q => q.Choices)
                .ToListAsync();
        }

        public async Task<Question?> GetQuestionWithChoicesAsync(int questionId)
        {
            return await _dbSet
                .Include(q => q.Choices)
                .FirstOrDefaultAsync(q => q.Id == questionId);
        }
    }
}
