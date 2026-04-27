using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_2
{
    public class CitizenProfile
    {
        // This class represents a citizen's profile based on their ID number and other details
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; set; }
        public string CitizenshipStatus { get; set; }

        // Constructor to initialize the citizen profile with name, ID, and citizenship status
        public CitizenProfile(string name, string id, string status)
        {
            FullName = name;
            IDNumber = id;
            CitizenshipStatus = status;
            Age = CalculateAge();
        }

        // This method calculates the age of the citizen based on
        // the first 6 digits of the ID number, which represent the birth date
        private int CalculateAge()
        {
            try
            {
                // Extract the birth date components from the ID number
                string yy = IDNumber.Substring(0, 2);
                string mm = IDNumber.Substring(2, 2);
                string dd = IDNumber.Substring(4, 2);

                // Convert the extracted strings to integers
                int year = int.Parse(yy);
                int month = int.Parse(mm);
                int day = int.Parse(dd);

                // Determine the full year based on the current year and the extracted year
                int currentYear = DateTime.Now.Year % 100;
                int fullYear = (year <= currentYear) ? 2000 + year : 1900 + year;

                // Create a DateTime object for the birth date
                DateTime birthDate = new DateTime(fullYear, month, day);
                int age = DateTime.Now.Year - birthDate.Year;

                // Adjust age if the birthday hasn't occurred yet this year
                if (DateTime.Now < birthDate.AddYears(age))
                    age--;

                return age;
            }
            catch
            {
                return 0;
            }
        }

        // This method validates the ID number based on
        // its length, numeric content, and the calculated age
        public string ValidateID()
        {
            // Check if the ID number is exactly 13 digits long
            if (IDNumber.Length != 13)
                return "Invalid ID: Must be 13 digits.";

            // Check if the ID number is numeric
            if (!long.TryParse(IDNumber, out _))
                return "Invalid ID: Must be numeric.";

            // Check if the calculated age is valid
            if (Age <= 0)
                return "Invalid ID: Invalid birth date.";

            // Return a valid message if all checks pass
            return $"Valid ID. Citizen is {Age} years old.";
        }
    }
}
