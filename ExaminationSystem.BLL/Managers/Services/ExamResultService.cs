using ExaminationSystem.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.BLL
{
    public class ExamResultService : IExamResultService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ExamResultService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ExamResult>> GetResultsByStudentIdAsync(int studentId)
        {
            return await _unitOfWork.ExamResults.GetResultsByStudentIdAsync(studentId);
        }

        public async Task<IEnumerable<ExamResult>> GetResultsByExamIdAsync(int examId)
        {
            return await _unitOfWork.ExamResults.GetResultsByExamIdAsync(examId);
        }

        public async Task<ExamResult?> GetResultWithAnswersAsync(int resultId)
        {
            return await _unitOfWork.ExamResults.GetResultWithAnswersAsync(resultId);
        }

        public async Task<bool> HasStudentTakenExamAsync(int studentId, int examId)
        {
            return await _unitOfWork.ExamResults.HasStudentTakenExamAsync(studentId, examId);
        }

        public int CreateResult(ExamResult result)
        {
            _unitOfWork.ExamResults.Add(result);
            _unitOfWork.Complete(); 

            return result.Id; 
        }
    }
}
