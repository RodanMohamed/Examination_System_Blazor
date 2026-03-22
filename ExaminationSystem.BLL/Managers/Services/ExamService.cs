using ExaminationSystem.DAL;
using System;
using System.Collections.Generic;
using System.Text;


namespace ExaminationSystem.BLL
{

    public class ExamService : IExamService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ExamService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Exam>> GetAllExamsAsync()
        {
            return await _unitOfWork.Exams.GetAllAsync();
        }

        public async Task<Exam?> GetExamByIdAsync(int id)
        {
            return await _unitOfWork.Exams.GetByIdAsync(id);
        }

        public async Task<Exam?> GetExamWithQuestionsAsync(int id)
        {
            return await _unitOfWork.Exams.GetExamWithQuestionsAsync(id);
        }

        //public async Task<IEnumerable<Exam>> GetActiveExamsAsync()
        //{
        //    return await _unitOfWork.Exams.GetActiveExamsAsync();
        //}

        public void CreateExam(Exam exam)
        {
            _unitOfWork.Exams.Add(exam);
            _unitOfWork.Complete();
        }

        public void UpdateExam(int id, string title, string description,
                               decimal passingScore, int durationMinutes,
                               DateTime? startDate, DateTime? endDate)
        {
            var exam = _unitOfWork.Exams.GetByIdAsync(id).Result;

            if (exam is null)
            {
                return;
            }

            // Just change properties — EF is watching!
            exam.Title = title;
            exam.Description = description;
            exam.PassingScore = passingScore;
            exam.DurationMinutes = durationMinutes;
            exam.StartDate = startDate;
            exam.EndDate = endDate;
            exam.UpdatedAt = DateTime.UtcNow;

            // No Update() call — EF detected the changes automatically
            _unitOfWork.Complete();
        }

        public void DeleteExam(int id)
        {
            var exam = _unitOfWork.Exams.GetByIdAsync(id).Result;

            if (exam is null)
            {
                return;
            }

            // Soft delete — don't actually remove from DB
            exam.IsDeleted = true;
            exam.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Complete();
        }
    }
    }
