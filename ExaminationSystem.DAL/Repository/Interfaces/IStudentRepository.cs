using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem.DAL.Repository.Interfaces
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<Student?> GetByEmailAsync(string email);
        Task<Student?> GetByStudentCodeAsync(string code);
    }
}
