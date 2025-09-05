using System.Collections.Generic;
using System.Linq;
using StudentMvcAppzy.Datazy.Models;
using StudentMvcAppzy.Entitieszy.DTOs;

namespace StudentMvcAppzy.Serviceszy
{
    public class StudentServicezy : IStudentServicezy
    {
        private readonly StudentDbContextzy _context;
        public StudentServicezy(StudentDbContextzy context) => _context = context;

        public List<StudentDtozy> GetAll() =>
            _context.Students.Select(s => new StudentDtozy
            {
                Id = s.Id,
                Name = s.Name ?? "",
                Age = s.Age,
                Course = s.Course ?? ""
            }).ToList();

        public StudentDtozy? GetById(int id)
        {
            var s = _context.Students.Find(id);
            if (s == null) return null;
            return new StudentDtozy { Id = s.Id, Name = s.Name ?? "", Age = s.Age, Course = s.Course ?? "" };
        }

        public void Add(StudentDtozy dto)
        {
            var e = new Studentzy { Name = dto.Name, Age = dto.Age, Course = dto.Course };
            _context.Students.Add(e);
            _context.SaveChanges();
            dto.Id = e.Id;
        }

        public void Update(StudentDtozy dto)
        {
            var e = _context.Students.Find(dto.Id);
            if (e == null) return;
            e.Name = dto.Name; e.Age = dto.Age; e.Course = dto.Course;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var e = _context.Students.Find(id);
            if (e == null) return;
            _context.Students.Remove(e);
            _context.SaveChanges();
        }
    }
}
