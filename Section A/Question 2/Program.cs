using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_2
{
    // Simple console ATM demo.
    // Prompts the user for their name, account balance and withdrawal amount,
    // validates input and displays the updated balance and transaction time.
    internal class Program
    {
        // Entry point for the application
        static void Main(string[] args)
        {
            // Header displayed to the user
            Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====");

            // Prompt for the user's name and ensure a non-empty response
            // Prompts the users name
            string name;
            // Loop until a valid name is entered
            // (non-empty and not just whitespace)
            do
            {
                // Ask the user for their name
                Console.WriteLine("HI, WHAT IS YOUR NAME?");
                // Read the user's input and assign it to the name variable
                name = Console.ReadLine() ?? string.Empty;
            } while (string.IsNullOrWhiteSpace(name));

            // Normalize and greet the user
            name = name.ToUpper();
            Console.WriteLine();

            // Display welcome message and prompt for monetary inputs
            Console.WriteLine("WELCOME " + name + "!");
            // Read and validate decimal values for balance and withdrawal
            decimal balance;
            while (true)
            {
                // Prompt and validate the account balance,
                // ensuring it is a non-negative decimal
                Console.Write("Enter account balance: ");
                var input = Console.ReadLine();
                // Try to parse the input as a decimal and check if it's non-negative
                if (decimal.TryParse(input, out balance) && balance >= 0)
                    break;

                // Inform the user about invalid balance input
                Console.WriteLine("Please enter a valid non-negative number for the balance.");
            }

            decimal withdrawalAmount;
            // Prompt and validate the withdrawal amount, ensuring it does not exceed the balance
            while (true)
            {
                Console.Write("Enter withdrawal amount: ");
                var input = Console.ReadLine();
                if (decimal.TryParse(input, out withdrawalAmount) && withdrawalAmount >= 0)
                {
                    // Check for sufficient funds
                    if (withdrawalAmount > balance)
                    {
                        // Inform the user about insufficient funds and prompt again
                        Console.WriteLine("Insufficient funds. Enter a smaller amount.");
                        // Continue the loop to prompt for a valid withdrawal amount
                        continue;
                    }

                    // Valid withdrawal amount, exit the loop
                    break;
                }

                // Inform the user about invalid withdrawal input
                Console.WriteLine("Please enter a valid non-negative number for the withdrawal amount.");
            }

            Console.WriteLine();

            // Display the result of the transaction and the timestamp
            Console.WriteLine("Withdrawal successful!");
            Console.WriteLine($"Updated balance {balance - withdrawalAmount:F2}");
            Console.WriteLine($"Transaction Time: {DateTime.Now:dd MMM yyyy HH:mm:ss}");
            Console.ReadLine();
        }
    }
}
