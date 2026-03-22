using ExaminationSystem.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.BLL
{
    public interface IQuestionService
    {
        Task<IEnumerable<Question>> GetAllQuestionsAsync();
        Task<Question?> GetQuestionByIdAsync(int id);
        Task<IEnumerable<Question>> GetQuestionsByExamIdAsync(int examId);
        Task<Question?> GetQuestionWithChoicesAsync(int questionId);
        void CreateQuestion(Question question);
        void UpdateQuestion(int id, string text, QuestionType questionType,
                                  int orderIndex, int points, string? correctAnswer);
        void DeleteQuestion(int id);
    }
}
