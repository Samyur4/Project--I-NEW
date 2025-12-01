class GuessTheNumberGame
{
    // Encapsulation: Private fields (data hiding)
    private int secretNumber;
    private int attempts;
    private int minRange;
    private int maxRange;
    private string projectPath;
    private List<int> guessHistory; // Using List as array-like structure

    // Properties for encapsulation
    public int Attempts { get { return attempts; } }
    public int MinRange { get { return minRange; } }
    public int MaxRange { get { return maxRange; } }

    public GuessTheNumberGame()
    {
        projectPath = Directory.GetCurrentDirectory();
        guessHistory = new List<int>();
        attempts = 0;
    }

    public void Play()
    {
        Console.WriteLine("\n=== GUESS THE NUMBER GAME ===");
        Console.WriteLine("Welcome to the Guess the Number game!");

        // Get range from user with validation
        GetGameRange();

        // Generate random number
        Random random = new Random();
        secretNumber = random.Next(minRange, maxRange + 1);

        Console.WriteLine($"\nI'm thinking of a number between {minRange} and {maxRange}.");
        Console.WriteLine("Try to guess it!");

        bool gameWon = false;
        int userGuess = 0;

        // Main game loop - demonstrates loop operators
        while (!gameWon)
        {
            Console.Write($"\nAttempt #{attempts + 1} - Enter your guess: ");

            // Input validation and error handling
            if (int.TryParse(Console.ReadLine(), out userGuess))
            {
                // Validate range
                if (userGuess < minRange || userGuess > maxRange)
                {
                    Console.WriteLine($"Please enter a number between {minRange} and {maxRange}.");
                    continue;
                }

                attempts++;
                guessHistory.Add(userGuess); // Store guess in history array

                // Conditional operators - check guess
                if (userGuess == secretNumber)
                {
                    gameWon = true;
                    Console.WriteLine($"\n🎉 Congratulations! You guessed the number {secretNumber} correctly!");
                    Console.WriteLine($"It took you {attempts} attempt(s).");
                    DisplayGuessHistory();
                    SaveGameResult(true);
                }
                else if (userGuess < secretNumber)
                {
                    Console.WriteLine("Hint: The number is HIGHER than your guess.");
                }
                else
                {
                    Console.WriteLine("Hint: The number is LOWER than your guess.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
        }
    }

    private void GetGameRange()
    {
        bool validRange = false;

        // Loop until valid range is entered
        while (!validRange)
        {
            Console.Write("Enter minimum number (default 1): ");
            string minInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(minInput))
            {
                minRange = 1;
            }
            else if (int.TryParse(minInput, out minRange))
            {
                // Valid input
            }
            else
            {
                Console.WriteLine("Invalid input. Using default value of 1.");
                minRange = 1;
            }

            Console.Write("Enter maximum number (default 100): ");
            string maxInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(maxInput))
            {
                maxRange = 100;
            }
            else if (int.TryParse(maxInput, out maxRange))
            {
                // Valid input
            }
            else
            {
                Console.WriteLine("Invalid input. Using default value of 100.");
                maxRange = 100;
            }

            // Validate that min < max
            if (minRange >= maxRange)
            {
                Console.WriteLine("Error: Minimum must be less than maximum. Please try again.");
            }
            else
            {
                validRange = true;
            }
        }
    }

    private void DisplayGuessHistory()
    {
        if (guessHistory.Count > 0)
        {
            Console.WriteLine("\nYour guess history:");
            // Array iteration demonstration
            for (int i = 0; i < guessHistory.Count; i++)
            {
                Console.WriteLine($"  Attempt {i + 1}: {guessHistory[i]}");
            }
        }
    }

    private void SaveGameResult(bool won)
    {
        string historyFile = Path.Combine(projectPath, "game_history.txt");
        string result = won ? "Won" : "Lost";
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string record = $"[{timestamp}] Game Result: {result} | Range: {minRange}-{maxRange} | Attempts: {attempts} | Secret Number: {secretNumber}";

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
            Console.WriteLine("\nGame result saved to history file.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving game result: {ex.Message}");
        }
    }

    public bool DeleteHistoryFile()
    {
        string historyFile = Path.Combine(projectPath, "game_history.txt");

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

    private void SaveGameResult(bool won, string customMessage)
    {
        string historyFile = Path.Combine(projectPath, "game_history.txt");
        string result = won ? "Won" : "Lost";
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string record = $"[{timestamp}] Game Result: {result} | Range: {minRange}-{maxRange} | Attempts: {attempts} | Secret Number: {secretNumber} | Note: {customMessage}";

        try
        {
            if (File.Exists(historyFile))
            {
                File.AppendAllText(historyFile, record + Environment.NewLine);
            }
            else
            {
                File.WriteAllText(historyFile, record + Environment.NewLine);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving game result: {ex.Message}");
        }
    }
}
