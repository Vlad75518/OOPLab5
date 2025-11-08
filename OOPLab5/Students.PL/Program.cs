using System;
using System.IO;
using Students.BLL;
using Students.DAL;

namespace Students.PL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string dataFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "students.txt");

            IStudentRepository repository = new FileStudentRepository(dataFilePath);
            var service = new StudentService(repository);

            Console.WriteLine("Усі студенти з файлу:\n");
            foreach (var student in service.GetAllStudents())
            {
                Console.WriteLine(student);
            }

            Console.WriteLine();

            int countNoScholarship = service.CountFourthCourseStudentsWithoutScholarship();
            Console.WriteLine($"Кількість студентів 4-го курсу без стипендії: {countNoScholarship}");

            Console.WriteLine("\nСписок студентів 4-го курсу без стипендії:\n");
            foreach (var s in service.GetFourthCourseStudentsWithoutScholarship())
            {
                Console.WriteLine(s);
            }

            Console.WriteLine("\nДемонстрація додаткових сутностей та вмінь:\n");

            var mountaineer = new Mountaineer("Климчук", "Андрій", 4, "SC010", 0m, "КВ", "123456");
            bool canHike = mountaineer.CanGoToMountains(hasEquipment: true, goodWeather: true);
            Console.WriteLine($"{mountaineer.FirstName} може піти в похід? {(canHike ? "так" : "ні")}");

            var postman = new Postman("Шевченко", "Олег", 2, "SC020", 0m, "АН", "654321");
            Console.WriteLine(postman.DeliverMail("вул. Студентська, 1"));

            Console.WriteLine(mountaineer.Draw("краєвид Карпат"));

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}
