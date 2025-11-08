using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Students.BLL;

namespace Students.DAL
{
    public class FileStudentRepository : IStudentRepository
    {
        private readonly string _filePath;

        public FileStudentRepository(string filePath)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        }

        public IEnumerable<Student> GetAll()
        {
            var result = new List<Student>();

            if (!File.Exists(_filePath))
                return result;

            var lines = File.ReadAllLines(_filePath);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(';');
                if (parts.Length != 7)
                    continue;

                try
                {
                    var student = new Student(
                        lastName: parts[0].Trim(),
                        firstName: parts[1].Trim(),
                        course: int.Parse(parts[2].Trim()),
                        studentCardNumber: parts[3].Trim(),
                        scholarship: decimal.Parse(parts[4].Trim(), CultureInfo.InvariantCulture),
                        passportSeries: parts[5].Trim(),
                        passportNumber: parts[6].Trim()
                    );

                    result.Add(student);
                }
                catch
                {
                }
            }

            return result;
        }

        public void SaveAll(IEnumerable<Student> students)
        {
            var lines = students.Select(s => string.Join(";", new[]
            {
                s.LastName,
                s.FirstName,
                s.Course.ToString(),
                s.StudentCardNumber,
                s.Scholarship.ToString(CultureInfo.InvariantCulture),
                s.PassportSeries,
                s.PassportNumber
            }));

            File.WriteAllLines(_filePath, lines);
        }
    }
}
