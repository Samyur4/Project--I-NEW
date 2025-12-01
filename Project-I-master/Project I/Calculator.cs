class Calculator
{
    // Encapsulation: Private fields
    private string projectPath;
    private double result;
    private string operationHistory;

    // Properties for encapsulation
    public double Result { get { return result; } }

    public Calculator()
    {
        projectPath = Directory.GetCurrentDirectory();
        result = 0;
        operationHistory = "";
    }

    public void Run()
    {
        Console.WriteLine("\n=== CALCULATOR ===");
        Console.WriteLine("Welcome to the Calculator!");

        bool continueCalculating = true;

        // Main calculator loop
        while (continueCalculating)
        {
            // Get first number with validation
            double num1 = GetValidNumber("Enter the first number: ");

            // Get operation
            char operation = GetValidOperation();

            // Get second number with validation
            double num2 = GetValidNumber("Enter the second number: ");

            // Perform calculation
            bool success = PerformCalculation(num1, operation, num2);

            if (success)
            {
                Console.WriteLine($"\nResult: {num1} {operation} {num2} = {result}");
                SaveCalculationToHistory(num1, operation, num2, result);
            }

            // Ask if user wants to continue
            Console.Write("\nDo you want to perform another calculation? (y/n): ");
            string continueInput = Console.ReadLine()?.ToLower();

            // Conditional operator
            continueCalculating = (continueInput == "y" || continueInput == "yes");
        }
    }

    private double GetValidNumber(string prompt)
    {
        double number = 0;
        bool validInput = false;

        // Loop until valid input is received
        while (!validInput)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            // Input validation
            if (double.TryParse(input, out number))
            {
                validInput = true;
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
        }

        return number;
    }

    private char GetValidOperation()
    {
        char operation = '+';
        bool validOperation = false;

        // Loop until valid operation is entered
        while (!validOperation)
        {
            Console.WriteLine("\nSelect an operation:");
            Console.WriteLine("+ for Addition");
            Console.WriteLine("- for Subtraction");
            Console.WriteLine("* for Multiplication");
            Console.WriteLine("/ for Division");
            Console.Write("Enter operation: ");

            string input = Console.ReadLine();

            // Input validation - check if single character and valid operation
            if (!string.IsNullOrWhiteSpace(input) && input.Length == 1)
            {
                operation = input[0];

                // Conditional operators - validate operation
                if (operation == '+' || operation == '-' || operation == '*' || operation == '/')
                {
                    validOperation = true;
                }
                else
                {
                    Console.WriteLine("Invalid operation! Please enter +, -, *, or /.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a single character operation.");
            }
        }

        return operation;
    }

    private bool PerformCalculation(double num1, char operation, double num2)
    {
        try
        {
            // Conditional operators - switch statement for different operations
            switch (operation)
            {
                case '+':
                    result = num1 + num2; // Addition
                    return true;

                case '-':
                    result = num1 - num2; // Subtraction
                    return true;

                case '*':
                    result = num1 * num2; // Multiplication
                    return true;

                case '/':
                    // Error handling for division by zero
                    if (num2 == 0)
                    {
                        Console.WriteLine("Error: Division by zero is not allowed!");
                        return false;
                    }
                    result = num1 / num2; // Division
                    return true;

                default:
                    Console.WriteLine("Invalid operation!");
                    return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during calculation: {ex.Message}");
            return false;
        }
    }

    private void SaveCalculationToHistory(double num1, char operation, double num2, double result)
    {
        string historyFile = Path.Combine(projectPath, "calculator_history.txt");
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string record = $"[{timestamp}] {num1} {operation} {num2} = {result}";

        try
        {
            // File creation/editing - append to file
            if (File.Exists(historyFile))
            {
                // Edit existing file (append)
                File.AppendAllText(historyFile, record + Environment.NewLine);
            }
            else
            {
                // Create new file
                File.WriteAllText(historyFile, record + Environment.NewLine);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving calculation: {ex.Message}");
        }
    }

    public bool DeleteHistoryFile()
    {
        string historyFile = Path.Combine(projectPath, "calculator_history.txt");

        try
        {
            if (File.Exists(historyFile))
            {
                // File deletion operation
                File.Delete(historyFile);
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting file: {ex.Message}");
            return false;
        }
    }

    private bool PerformCalculation(double num1, char operation, double num2, bool validateRange)
    {
        // Additional validation for range if requested
        if (validateRange)
        {
            if (num1 < -1000000 || num1 > 1000000 || num2 < -1000000 || num2 > 1000000)
            {
                Console.WriteLine("Error: Numbers must be between -1,000,000 and 1,000,000.");
                return false;
            }
        }

        // Call the original method
        return PerformCalculation(num1, operation, num2);
    }
}
