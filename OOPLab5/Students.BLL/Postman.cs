namespace Students.BLL
{
    public class Postman : Student
    {
        public Postman(
            string lastName,
            string firstName,
            int course,
            string studentCardNumber,
            decimal scholarship,
            string passportSeries,
            string passportNumber)
            : base(lastName, firstName, course, studentCardNumber, scholarship, passportSeries, passportNumber)
        {
        }

        public string DeliverMail(string address)
        {
            return $"{FirstName} {LastName} доставляє пошту за адресою: {address}.";
        }
    }
}
