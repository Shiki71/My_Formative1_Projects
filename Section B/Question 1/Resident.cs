using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_1
{
    public class Resident
    {
        // Properties to store resident information and utility usage
        public string Name { get; set; }
        public string Address { get; set; }
        public string AccountNumber { get; set; }

        // Dictionary to store monthly utility usage by type (e.g., "Electricity", "Water")
        public Dictionary<string, double> MonthlyUtilityUsage { get; set; }

        // Constructor to initialize resident information and utility usage dictionary
        public Resident(string name, string address, string accountNumber)
        {
            // Initialize properties with provided values
            Name = name;
            Address = address;
            AccountNumber = accountNumber;
            // Initialize the utility usage dictionary to store usage data
            MonthlyUtilityUsage = new Dictionary<string, double>();
        }

        // Method to add or update utility usage for a specific type
        public void AddOrUpdateUtilityUsage(string type, double usage)
        {
            // If the utility type already exists,
            // update the usage; otherwise, add a new entry
            MonthlyUtilityUsage[type] = usage;
        }

        // Override ToString method to provide a string representation of the resident and their utility usage 
        public override string ToString()
        {
            // Use StringBuilder for efficient string concatenation
            var sb = new StringBuilder();
            sb.AppendLine($"Resident: {Name}");
            sb.AppendLine($"Address: {Address}");
            sb.AppendLine($"Account: {AccountNumber}");

            // Append utility usage details
            foreach (var u in MonthlyUtilityUsage)
                sb.AppendLine($"{u.Key}: {u.Value}");

            // Return the constructed string representation of the resident
            return sb.ToString();
        }
    }
}
