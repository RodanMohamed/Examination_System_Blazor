using ExaminationSystem.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.BLL
{
    public class QuestionService : IQuestionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public QuestionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Question>> GetAllQuestionsAsync()
        {
            return await _unitOfWork.Questions.GetAllAsync();
        }

        public async Task<Question?> GetQuestionByIdAsync(int id)
        {
            return await _unitOfWork.Questions.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Question>> GetQuestionsByExamIdAsync(int examId)
        {
            return await _unitOfWork.Questions.GetQuestionsByExamIdAsync(examId);
        }

        public async Task<Question?> GetQuestionWithChoicesAsync(int questionId)
        {
            return await _unitOfWork.Questions.GetQuestionWithChoicesAsync(questionId);
        }

        public void CreateQuestion(Question question)
        {
            _unitOfWork.Questions.Add(question);
            _unitOfWork.Complete();
        }

        public void UpdateQuestion(int id, string text, QuestionType questionType,
                                   int orderIndex, int points, string? correctAnswer)
        {
            var question = _unitOfWork.Questions.GetByIdAsync(id).Result;

            if (question is null)
            {
                return;
            }

            question.Text = text;
            question.QuestionType = questionType;
            question.OrderIndex = orderIndex;
            question.Points = points;
            question.CorrectAnswer = correctAnswer;

            _unitOfWork.Complete();
        }

        public void DeleteQuestion(int id)
        {
            var question = _unitOfWork.Questions.GetByIdAsync(id).Result;

            if (question is null)
            {
                return;
            }

            _unitOfWork.Questions.Delete(question);
            _unitOfWork.Complete();
        }
    }
}
