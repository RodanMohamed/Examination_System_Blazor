using ExaminationSystem.DAL.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL.Repository.Implementations
{
    public class ExamResultRepository : GenericRepository<ExamResult>, IExamResultRepository
    {
        public ExamResultRepository(DbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ExamResult>> GetResultsByStudentIdAsync(int studentId)
        {
            return await _dbSet
                .Where(r => r.StudentId == studentId)
                .Include(r => r.Exam)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ExamResult>> GetResultsByExamIdAsync(int examId)
        {
            return await _dbSet
                .Where(r => r.ExamId == examId)
                .Include(r => r.Student)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<ExamResult?> GetResultWithAnswersAsync(int resultId)
        {
            return await _dbSet
                .Include(r => r.StudentAnswers)
                    .ThenInclude(a => a.Question)
                .Include(r => r.StudentAnswers)
                    .ThenInclude(a => a.Choice)
                .FirstOrDefaultAsync(r => r.Id == resultId);
        }

        public async Task<bool> HasStudentTakenExamAsync(int studentId, int examId)
        {
            return await _dbSet.AnyAsync(r => r.StudentId == studentId
                                           && r.ExamId == examId);
        }
    }
}
