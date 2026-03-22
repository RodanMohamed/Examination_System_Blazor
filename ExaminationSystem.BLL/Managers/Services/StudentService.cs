using ExaminationSystem.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.BLL
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StudentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _unitOfWork.Students.GetAllAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _unitOfWork.Students.GetByIdAsync(id);
        }

        public async Task<Student?> GetByEmailAsync(string email)
        {
            return await _unitOfWork.Students.GetByEmailAsync(email);
        }

        public async Task<Student?> GetByStudentCodeAsync(string code)
        {
            return await _unitOfWork.Students.GetByStudentCodeAsync(code);
        }

        public void CreateStudent(Student student)
        {
            _unitOfWork.Students.Add(student);
            _unitOfWork.Complete();
        }

        public void UpdateStudent(int id, string firstName, string lastName,
                                  string email, string studentCode)
        {
            var student = _unitOfWork.Students.GetByIdAsync(id).Result;

            if (student is null)
            {
                return;
            }

            student.FirstName = firstName;
            student.LastName = lastName;
            student.Email = email;
            student.StudentCode = studentCode;
            student.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Complete();
        }

        public void DeleteStudent(int id)
        {
            var student = _unitOfWork.Students.GetByIdAsync(id).Result;

            if (student is null)
            {
                return;
            }

            // Soft delete
            student.IsDeleted = true;
            student.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Complete();
        }
    }
}
