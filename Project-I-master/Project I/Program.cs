class Program
{
    // Different types of variables demonstration
    private static string projectPath = Directory.GetCurrentDirectory(); // string variable
    private static int menuChoice = 0; // int variable
    private static bool isRunning = true; // bool variable
    private static double version = 1.0; // double variable
    private static char separator = '='; // char variable
    private static string[] menuOptions = { "Play Guess the Number Game", "Use Calculator", "View Game History", "Exit" }; // string array

    static void Main(string[] args)
    {
        // Display welcome message
        Console.WriteLine("Welcome to IT Step Project!");
        Console.WriteLine($"Version: {version}");
        Console.WriteLine(new String(separator, 50));

        // Main program loop - demonstrates loop operators
        while (isRunning)
        {
            DisplayMainMenu();

            // Input validation with error handling
            if (int.TryParse(Console.ReadLine(), out menuChoice))
            {
                // Conditional operators demonstration
                switch (menuChoice)
                {
                    case 1:
                        RunGuessTheNumberGame();
                        break;
                    case 2:
                        RunCalculator();
                        break;
                    case 3:
                        ViewHistory();
                        break;
                    case 4:
                        isRunning = false;
                        Console.WriteLine("Thank you for using the application. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please select a number between 1-4.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }

            if (isRunning)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void DisplayMainMenu()
    {
        Console.WriteLine("\n=== MAIN MENU ===");

        // Array usage demonstration - iterating through menu options array
        for (int i = 0; i < menuOptions.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {menuOptions[i]}");
        }

        Console.Write($"Please select an option (1-{menuOptions.Length}): ");
    }

    static void RunGuessTheNumberGame()
    {
        // Demonstrates OOP - creating an instance of a class
        GuessTheNumberGame game = new GuessTheNumberGame();
        game.Play();
    }

    static void RunCalculator()
    {
        // Demonstrates OOP - creating an instance of a class
        Calculator calculator = new Calculator();
        calculator.Run();
    }

    static void ViewHistory()
    {
        Console.WriteLine("\n=== HISTORY & FILE MANAGEMENT ===");
        Console.WriteLine("1. View Game History");
        Console.WriteLine("2. View Calculator History");
        Console.WriteLine("3. Delete Game History");
        Console.WriteLine("4. Delete Calculator History");
        Console.WriteLine("5. Back to Main Menu");
        Console.Write("Select an option (1-5): ");

        if (int.TryParse(Console.ReadLine(), out int choice))
        {
            // Array of file names for easy access
            string[] fileNames = { "game_history.txt", "calculator_history.txt" };

            switch (choice)
            {
                case 1:
                    ReadHistoryFile(fileNames[0]);
                    break;
                case 2:
                    ReadHistoryFile(fileNames[1]);
                    break;
                case 3:
                    Console.Write("Are you sure you want to delete game history? (y/n): ");
                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        DeleteHistoryFile(fileNames[0]);
                    }
                    break;
                case 4:
                    Console.Write("Are you sure you want to delete calculator history? (y/n): ");
                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        DeleteHistoryFile(fileNames[1]);
                    }
                    break;
                case 5:
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }
    }

    static void ReadHistoryFile(string fileName)
    {
        string filePath = Path.Combine(projectPath, fileName);

        try
        {
            if (File.Exists(filePath))
            {
                Console.WriteLine($"\n=== Contents of {fileName} ===");
                // Array usage - reading file into string array
                string[] historyLines = File.ReadAllLines(filePath);

                if (historyLines.Length > 0)
                {
                    // Loop through array
                    foreach (string line in historyLines)
                    {
                        Console.WriteLine(line);
                    }
                }
                else
                {
                    Console.WriteLine("File is empty.");
                }
            }
            else
            {
                Console.WriteLine($"File {fileName} does not exist.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading file: {ex.Message}");
        }
    }

    static void DeleteHistoryFile(string fileName)
    {
        string filePath = Path.Combine(projectPath, fileName);

        try
        {
            if (File.Exists(filePath))
            {
                // File deletion operation
                File.Delete(filePath);
                Console.WriteLine($"File {fileName} deleted successfully.");
            }
            else
            {
                Console.WriteLine($"File {fileName} does not exist.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting file: {ex.Message}");
        }
    }
}
