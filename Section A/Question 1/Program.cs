using System;
using System.Collections.Generic;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Prompt the user for the student's name and read it from the console
                Console.Write("Enter student name: ");
                var name = Console.ReadLine();

                // Prompt and read three subject marks as strings. They will be converted
                // to integers before calculations. No validation is performed here.
                Console.Write("Enter mark of Subject 1: ");
                var mark1 = Console.ReadLine();
                Console.Write("Enter mark of Subject 2: ");
                var mark2 = Console.ReadLine();
                Console.Write("Enter mark of Subject 3: ");
                var mark3 = Console.ReadLine();
                Console.WriteLine();

                // Convert the string inputs to integers and compute total and average.
                // Convert.ToInt32 will throw if the input is not a valid integer.
                var totalMarks = Convert.ToInt32(mark1) + Convert.ToInt32(mark2) + Convert.ToInt32(mark3);
                var averageMarks = totalMarks / 3; // integer division is fine; formatting below shows one decimal

                // Display formatted student results. The average is formatted to one
                // decimal place. The result uses a conditional (ternary) expression to
                // decide Pass/Fail based on the average threshold of 50.
                Console.WriteLine("===== STUDENT RESULTS =====");
                Console.WriteLine($"Name: {name}");
                Console.WriteLine($"Total Marks: {totalMarks}");
                Console.WriteLine($"Average Marks: {averageMarks:F1}");
                Console.WriteLine($"Result: {(averageMarks >= 50 ? "Pass" : "Fail")} ");

                // Show the timestamp when the results were issued. The date/time is
                // formatted as: dd MMM yyyy HH:mm:ss (e.g. 21 Apr 2026 14:30:05)
                Console.WriteLine($"Results Issued At: {DateTime.Now: dd MMM yyyy HH:mm:ss}");
                Console.WriteLine();

                // Wait for the user to press Enter before exiting so they can read
                // the output when running the program from a console window.
                Console.WriteLine("Press any key to exit...");
                Console.ReadLine();
            }
            catch (FormatException ex)
            {
                // Handle the case where the user input for marks is not a valid integer.
                Console.WriteLine("Error: Please enter valid integer marks. " + ex.Message);
            }
            catch (Exception ex)
            {
                // Handle any other unexpected exceptions.
                Console.WriteLine("An unexpected error occurred: " + ex.Message);
            }
        }
    }
}
