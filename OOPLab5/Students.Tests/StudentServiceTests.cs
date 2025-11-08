using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using Students.BLL;

namespace Students.Tests
{
    [TestClass]
    public class StudentServiceTests
    {
        [TestMethod]
        public void CountFourthCourseStudentsWithoutScholarship_ReturnsCorrectCount()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student("Іванов", "Іван", 4, "SC001", 0m, "AB", "123456"),
                new Student("Петров", "Петро", 4, "SC002", 1500m, "CD", "654321"),
                new Student("Сидоренко", "Олена", 3, "SC003", 0m, "EF", "111111")
            };

            var repo = new InMemoryStudentRepository(students);
            var service = new StudentService(repo);

            // Act
            int count = service.CountFourthCourseStudentsWithoutScholarship();

            // Assert
            Assert.AreEqual(1, count);
        }

        [TestMethod]
        public void GetFourthCourseStudentsWithoutScholarship_ReturnsOnlyFourthCourseWithoutScholarship()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student("Іванов", "Іван", 4, "SC001", 0m, "AB", "123456"),
                new Student("Петров", "Петро", 4, "SC002", 1500m, "CD", "654321"),
                new Student("Сидоренко", "Олена", 4, "SC003", 0m, "EF", "111111"),
                new Student("Степаненко", "Степан", 2, "SC004", 0m, "GH", "222222")
            };

            var repo = new InMemoryStudentRepository(students);
            var service = new StudentService(repo);

            // Act
            var result = service.GetFourthCourseStudentsWithoutScholarship();

            // Assert
            var list = new List<Student>(result);
            Assert.AreEqual(2, list.Count);
            Assert.IsTrue(list.TrueForAll(s => s.Course == 4 && !s.HasScholarship));
        }

        [TestMethod]
        public void Student_Constructor_ThrowsException_WhenCourseIsInvalid()
        {
            // Arrange
            bool exceptionThrown = false;

            // Act
            try
            {
                var s = new Student("Іванов", "Іван", 0, "SC001", 0m, "AB", "123456");
            }
            catch (ArgumentOutOfRangeException)
            {
                exceptionThrown = true;
            }

            // Assert
            Assert.IsTrue(exceptionThrown,
                "Очікувався ArgumentOutOfRangeException при некоректному курсі, але він не був викинутий.");
        }

        [TestMethod]
        public void Student_Constructor_ThrowsException_WhenScholarshipIsNegative()
        {
            // Arrange
            bool exceptionThrown = false;

            // Act
            try
            {
                var s = new Student("Іванов", "Іван", 4, "SC001", -100m, "AB", "123456");
            }
            catch (ArgumentOutOfRangeException)
            {
                exceptionThrown = true;
            }

            // Assert
            Assert.IsTrue(exceptionThrown,
                "Очікувався ArgumentOutOfRangeException при від'ємній стипендії, але він не був викинутий.");
        }

        [TestMethod]
        public void Mountaineer_CanGoToMountains_ReturnsTrue_WhenEquipmentAndWeatherAreGood()
        {
            // Arrange
            var m = new Mountaineer("Климчук", "Андрій", 4, "SC010", 0m, "КВ", "123456");

            // Act
            bool canGo = m.CanGoToMountains(hasEquipment: true, goodWeather: true);

            // Assert
            Assert.IsTrue(canGo);
        }

        [TestMethod]
        public void Mountaineer_CanGoToMountains_ReturnsFalse_WhenWeatherIsBad()
        {
            // Arrange
            var m = new Mountaineer("Климчук", "Андрій", 4, "SC010", 0m, "КВ", "123456");

            // Act
            bool canGo = m.CanGoToMountains(hasEquipment: true, goodWeather: false);

            // Assert
            Assert.IsFalse(canGo);
        }

        [TestMethod]
        public void Student_Draw_ReturnsCorrectText()
        {
            // Arrange
            var s = new Student("Іванов", "Іван", 4, "SC001", 0m, "AB", "123456");

            // Act
            string result = s.Draw("пейзаж");

            // Assert
            StringAssert.Contains(result, "Іван");
            StringAssert.Contains(result, "малює");
        }
    }
}
