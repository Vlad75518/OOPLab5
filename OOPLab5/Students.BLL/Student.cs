using System;

namespace Students.BLL
{
    public class Student : ICanDraw
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }

        public int Course { get; private set; }          // 1..6
        public string StudentCardNumber { get; set; }

        public decimal Scholarship { get; private set; } // 0 => без стипендії

        public string PassportSeries { get; set; }
        public string PassportNumber { get; set; }

        public bool HasScholarship => Scholarship > 0;

        public Student(
            string lastName,
            string firstName,
            int course,
            string studentCardNumber,
            decimal scholarship,
            string passportSeries,
            string passportNumber)
        {
            LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
            FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
            StudentCardNumber = studentCardNumber ?? throw new ArgumentNullException(nameof(studentCardNumber));
            PassportSeries = passportSeries ?? throw new ArgumentNullException(nameof(passportSeries));
            PassportNumber = passportNumber ?? throw new ArgumentNullException(nameof(passportNumber));

            SetCourse(course);
            SetScholarship(scholarship);
        }

        public void SetCourse(int course)
        {
            if (course < 1 || course > 6)
                throw new ArgumentOutOfRangeException(nameof(course), "Курс повинен бути в межах 1-6.");
            Course = course;
        }

        public void SetScholarship(decimal scholarship)
        {
            if (scholarship < 0)
                throw new ArgumentOutOfRangeException(nameof(scholarship), "Стипендія не може бути від'ємною.");
            Scholarship = scholarship;
        }

        public string Draw(string subject)
        {
            return $"{FirstName} {LastName} малює: {subject}";
        }

        public override string ToString()
        {
            return $"{LastName} {FirstName}, курс: {Course}, " +
                   $"ст. квиток: {StudentCardNumber}, " +
                   $"стипендія: {Scholarship}, " +
                   $"паспорт: {PassportSeries} {PassportNumber}";
        }
    }
}
