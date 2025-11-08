using System;
using System.Collections.Generic;
using System.Linq;

namespace Students.BLL
{
    public class StudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public IEnumerable<Student> GetAllStudents()
        {
            return _repository.GetAll();
        }

        public IEnumerable<Student> GetFourthCourseStudentsWithoutScholarship()
        {
            return _repository.GetAll()
                              .Where(s => s.Course == 4 && !s.HasScholarship)
                              .ToList();
        }

        public int CountFourthCourseStudentsWithoutScholarship()
        {
            return GetFourthCourseStudentsWithoutScholarship().Count();
        }

        public void AddStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));

            var students = _repository.GetAll().ToList();
            students.Add(student);
            _repository.SaveAll(students);
        }
    }
}
