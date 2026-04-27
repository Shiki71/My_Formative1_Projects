using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_1
{
    public class UtilitiesManager
    {
        // List to store all service requests
        private List<ServiceRequest> serviceRequests = new List<ServiceRequest>();

        // Method to add a new service request to the list
        public void AddServiceRequest(ServiceRequest request)
        {
            // Add the provided service request to the list of service requests
            serviceRequests.Add(request);
        }

        // Method to retrieve all service requests
        public List<ServiceRequest> GetAllRequests()
        {
            // Return the list of all service requests
            return serviceRequests;
        }

        // Method to calculate the urgency score based on priority and severity
        public double CalculateUrgencyScore(ServiceRequest request)
        {
            // Assign weights to priority levels
            int priorityWeight;
            // Adjusted priority weights to better reflect urgency
            switch (request.PriorityLevel)
            {
                case ServiceRequest.PriorityLevelEnum.Low:
                    priorityWeight = 1;
                    break;
                case ServiceRequest.PriorityLevelEnum.Medium:
                    priorityWeight = 2;
                    break;
                case ServiceRequest.PriorityLevelEnum.High:
                    priorityWeight = 3;
                    break;
                case ServiceRequest.PriorityLevelEnum.Critical:
                    priorityWeight = 4;
                    break;
                default:
                    priorityWeight = 1;
                    break;
            }

            // Assign weights to severity levels
            int severityWeight;
            // Adjusted severity weights to better reflect urgency
            switch (request.SeverityLevel)
            {
                case ServiceRequest.SeverityLevelEnum.Minor:
                    severityWeight = 1;
                    break;
                case ServiceRequest.SeverityLevelEnum.Moderate:
                    severityWeight = 2;
                    break;
                case ServiceRequest.SeverityLevelEnum.Severe:
                    severityWeight = 3;
                    break;
                case ServiceRequest.SeverityLevelEnum.Emergency:
                    severityWeight = 4;
                    break;
                default:
                    severityWeight = 1;
                    break;
            }

            // Calculate and return the urgency score as a
            // product of priority and severity weights
            return priorityWeight * severityWeight;
        }

        // Method to calculate adjusted resolution time based on severity
        public double CalculateAdjustedResolutionTime(ServiceRequest request)
        {
            // Base hours from the estimated resolution time
            double baseHours = request.EstimatedResolutionTime.TotalHours;

            // Adjust the base hours based on severity level
            double multiplier;
            // Adjusted multipliers to better reflect the
            // impact of severity on resolution time
            switch (request.SeverityLevel)
            {
                case ServiceRequest.SeverityLevelEnum.Minor:
                    multiplier = 1.0;
                    break;
                case ServiceRequest.SeverityLevelEnum.Moderate:
                    multiplier = 1.2;
                    break;
                case ServiceRequest.SeverityLevelEnum.Severe:
                    multiplier = 1.8; // FIXED
                    break;
                case ServiceRequest.SeverityLevelEnum.Emergency:
                    multiplier = 2.0;
                    break;
                default:
                    multiplier = 1.0;
                    break;
            }
            return baseHours * multiplier;
        }

        // Method to calculate the overall impact score for a household based on urgency and utility usage
        public double CalculateHouseholdImpactScore(ServiceRequest request)
        {
            // Calculate the urgency score for the request
            double urgency = CalculateUrgencyScore(request);
            double usage = request.Resident.MonthlyUtilityUsage.Values.Sum();

            // Calculate and return the impact score as a
            // product of urgency and total utility usage,
            return (urgency * usage) / 5;
        }
    }
}
