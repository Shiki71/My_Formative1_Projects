using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Wrap the main logic in a try-catch block to handle potential exceptions gracefully
            try
            {
                // Initialize residents list and utilities manager
                var residents = new List<Resident>();
                var manager = new UtilitiesManager();

                // Display welcome message
                Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

                Console.Write("How many residents? ");
                int rCount = int.Parse(Console.ReadLine());

                // Collect resident information and utility usage
                for (int i = 0; i < rCount; i++)
                {
                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Address: ");
                    string address = Console.ReadLine();

                    Console.Write("Account: ");
                    string acc = Console.ReadLine();

                    // Create a new resident object with the collected information
                    var resident = new Resident(name, address, acc);

                    // For simplicity, we will ask for a single utility
                    // usage value (could be extended to multiple types)
                    Console.Write("Monthly Utility usage (kWh or liters): ");
                    double usage = double.Parse(Console.ReadLine());
                    resident.AddOrUpdateUtilityUsage("General", usage);

                    // Add the resident to the list of residents
                    residents.Add(resident);
                }

                // Collect service requests
                Console.Write("How many requests? ");
                int reqCount = int.Parse(Console.ReadLine());

                // Loop to collect service request details
                for (int i = 0; i < reqCount; i++)
                {
                    // Display residents for selection
                    Console.Write($"Select resident (1-{residents.Count}): ");
                    var resident = residents[int.Parse(Console.ReadLine()) - 1];

                    Console.Write("Request Type: ");
                    string typeInput = Console.ReadLine();

                    // For simplicity, we will treat all custom types as "Other"
                    var type = ServiceRequest.RequestTypeEnum.Other;

                    Console.Write("Priority (1-5): ");
                    int p = int.Parse(Console.ReadLine());

                    // Map priority input to enum
                    ServiceRequest.PriorityLevelEnum priority;
                    if (p <= 2) priority = ServiceRequest.PriorityLevelEnum.Low;
                    else if (p == 3) priority = ServiceRequest.PriorityLevelEnum.Medium;
                    else if (p == 4) priority = ServiceRequest.PriorityLevelEnum.High;
                    else priority = ServiceRequest.PriorityLevelEnum.Critical;

                    Console.Write("Severity (1-10): ");
                    int s = int.Parse(Console.ReadLine());

                    // Map severity input to enum
                    ServiceRequest.SeverityLevelEnum severity;
                    if (s <= 3) severity = ServiceRequest.SeverityLevelEnum.Minor;
                    else if (s <= 6) severity = ServiceRequest.SeverityLevelEnum.Moderate;
                    else if (s <= 9) severity = ServiceRequest.SeverityLevelEnum.Severe;
                    else severity = ServiceRequest.SeverityLevelEnum.Emergency;

                    // For simplicity, we will ask for estimated hours directly
                    Console.Write("Hours: ");
                    double hours = double.Parse(Console.ReadLine());

                    // Create and add the service request to the manager
                    var request = new ServiceRequest(
                        type,
                        priority,
                        severity,
                        TimeSpan.FromHours(hours),
                        resident,
                        typeInput
                    );
                    // Add the request to the manager
                    manager.AddServiceRequest(request);
                }

                var resolved = new List<(ServiceRequest, double)>();

                // Process each request to calculate scores and display reports
                foreach (var req in manager.GetAllRequests())
                {
                    // Calculate urgency, adjusted resolution time,
                    // and household impact score for each request
                    double urgency = manager.CalculateUrgencyScore(req);
                    double adjusted = manager.CalculateAdjustedResolutionTime(req);
                    double impact = manager.CalculateHouseholdImpactScore(req);

                    Console.WriteLine("\n==== Service Report ====");
                    Console.WriteLine($"Resident: {req.Resident.Name}");
                    Console.WriteLine($"Service Type: {req.CustomRequestType}");
                    Console.WriteLine($"Urgency Score: {urgency:F0}");
                    Console.WriteLine($"Adjusted Resolution: {adjusted:F0} hours");
                    Console.WriteLine($"Household Impact Score: {impact:F2}");

                    resolved.Add((req, urgency));
                }

                // Identify the request with the highest urgency score
                var highest = resolved.OrderByDescending(r => r.Item2).First();

                Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");
                Console.WriteLine("Highest priority issue:");
                Console.WriteLine($"Resident: {highest.Item1.Resident.Name}");
                Console.WriteLine($"Service Type: {highest.Item1.CustomRequestType}");
                Console.WriteLine($"Urgency Score: {highest.Item2:F0}");
                Console.WriteLine($"Adjusted Resolution: {manager.CalculateAdjustedResolutionTime(highest.Item1):F0} hours");
                Console.WriteLine($"Household Impact Score: {manager.CalculateHouseholdImpactScore(highest.Item1):F2}");

                Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
