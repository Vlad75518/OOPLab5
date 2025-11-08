using System.Collections.Generic;

namespace Students.BLL
{
    public interface IStudentRepository
    {
        IEnumerable<Student> GetAll();
        void SaveAll(IEnumerable<Student> students);
    }
}
