using System.Reflection.Metadata.Ecma335;

// Practical 2
// AUTHOR: Oisin Quinn
// VERSION: 1
// DATE: 29.09.25
class Program
{
    static void Main(string[] args)
    {
        int option;
        do
        {
            PrintMenu();
            option = InputOption();
            string message = GetMessage(option);
            Console.WriteLine(message);
        } while (option != 0);
        
    }

    static void PrintMenu()
    {
        Console.WriteLine("Please enter a valid option from below:");
        Console.WriteLine("1. Hello in French?");
        Console.WriteLine("2. Hello in Spanish?");
        Console.WriteLine("3. Hellow in German?");
        Console.WriteLine("4. Hello in Italian");
        Console.WriteLine("0. Exit application");
    }


    static int InputOption()
    {
        try {
        // Accept the users choice
        string input = Console.ReadLine();
        int choice = Convert.ToInt32(input);
        return choice;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error. {ex.Message}");
            return -1; // Always need return in catch or method error
        }
    }

    static string GetMessage(int choice)
    {
        switch (choice)
        {
            case 0:
                return "Goodbye!";
            case 1:
                return "Bonjour";
            case 2:
                return "Hola";
            case 3:
                return "Hallo";
            case 4:
                return "Ciao";
            default:
                return "Please enter a valid option.";
        }
    }
}


