using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_1
{
    public class ServiceRequest
    {
        // Enums to categorize service requests by type, priority, and severity
        public enum RequestTypeEnum
        {
            Repair,
            Installation,
            Inquiry,
            Maintenance,
            Other
        }

        // Priority levels to indicate the urgency of the service request
        public enum PriorityLevelEnum
        {
            Low,
            Medium,
            High,
            Critical
        }

        // Severity levels to indicate the impact of the issue on the resident
        public enum SeverityLevelEnum
        {
            Minor,
            Moderate,
            Severe,
            Emergency
        }

        // Properties to store service request details
        public RequestTypeEnum RequestType { get; set; }
        public PriorityLevelEnum PriorityLevel { get; set; }
        public SeverityLevelEnum SeverityLevel { get; set; }
        public TimeSpan EstimatedResolutionTime { get; set; }

        // Custom type for requests that don't fit predefined categories
        public string CustomRequestType { get; set; }

        // Reference to the resident who made the service request
        public Resident Resident { get; set; }

        // Constructor to initialize service request details
        public ServiceRequest(RequestTypeEnum type,
                              PriorityLevelEnum priority,
                              SeverityLevelEnum severity,
                              TimeSpan time,
                              Resident resident,
                              string customType)
        {
            // Initialize properties with provided values
            RequestType = type;
            PriorityLevel = priority;
            SeverityLevel = severity;
            EstimatedResolutionTime = time;
            Resident = resident;
            CustomRequestType = customType;
        }

        // Override ToString method to provide a string representation of the service request details
        public override string ToString()
        {
            // Return a formatted string with service request details,
            // including custom request type, priority, severity, and estimated resolution time
            return $"Service Type: {CustomRequestType}\n" +
                   $"Priority: {PriorityLevel}\n" +
                   $"Severity: {SeverityLevel}\n" +
                   $"Estimated Time: {EstimatedResolutionTime.TotalHours} hours";
        }
    }
}
