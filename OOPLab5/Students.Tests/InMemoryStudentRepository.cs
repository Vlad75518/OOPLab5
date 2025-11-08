using System.Collections.Generic;
using System.Linq;
using Students.BLL;

namespace Students.Tests
{
    internal class InMemoryStudentRepository : IStudentRepository
    {
        private readonly List<Student> _students;

        public InMemoryStudentRepository(IEnumerable<Student> students)
        {
            _students = students.ToList();
        }

        public IEnumerable<Student> GetAll()
        {
            return _students;
        }

        public void SaveAll(IEnumerable<Student> students)
        {
            _students.Clear();
            _students.AddRange(students);
        }
    }
}
