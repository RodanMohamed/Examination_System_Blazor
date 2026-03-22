using ExaminationSystem.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.BLL
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task<Student?> GetStudentByIdAsync(int id);
        Task<Student?> GetByEmailAsync(string email);
        Task<Student?> GetByStudentCodeAsync(string code);
        void CreateStudent(Student student);
        void UpdateStudent(int id, string firstName, string lastName,
                                  string email, string studentCode);
        void DeleteStudent(int id);
    }
}
