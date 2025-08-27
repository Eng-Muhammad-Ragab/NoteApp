using Microsoft.EntityFrameworkCore;
using NoteApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NoteApp.Data
{
    public class StudentData : IDataHelper<Student>
    {
        private readonly StudentContext _studentContext;

        public StudentData()
        {
            _studentContext = new StudentContext();
        }
        public async Task AddAsync(Student entity)
        {
            if (entity is not null)
            {
                await _studentContext.Students.AddAsync(entity);
                await _studentContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _studentContext.Students.FirstOrDefaultAsync(stu=>stu.StudentId==id);
            await Task.Run(() => _studentContext.Students.Remove(student!));
            await _studentContext.SaveChangesAsync();
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _studentContext.Students.ToListAsync();
        }

        public async Task<Student> GetAsync(int id)
        {
            return await _studentContext.Students.FirstOrDefaultAsync(student => student.StudentId == id)!;
        }

        public async Task UpdateAsync(int id, Student entity)
        {
            var student = await _studentContext.Students.FirstOrDefaultAsync(stu => stu.StudentId == id);
            if (student is not null)
            {
                student.Name = entity.Name;
                student.Age = entity.Age;
                student.Level = entity.Level;
                _studentContext.Students.Update(student);
                 _studentContext.SaveChanges();
            }
        }
    }
}
