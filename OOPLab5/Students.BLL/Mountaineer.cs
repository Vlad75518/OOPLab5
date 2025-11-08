namespace Students.BLL
{
    public class Mountaineer : Student
    {
        public Mountaineer(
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
        public bool CanGoToMountains(bool hasEquipment, bool goodWeather)
        {
            return hasEquipment && goodWeather;
        }
    }
}
