using System.Collections.Generic;
using StudentMvcAppzy.Entitieszy.DTOs;

namespace StudentMvcAppzy.Serviceszy
{
    public interface IStudentServicezy
    {
        List<StudentDtozy> GetAll();
        StudentDtozy? GetById(int id);
        void Add(StudentDtozy student);
        void Update(StudentDtozy student);
        void Delete(int id);
    }
}
