using System.Reflection.Metadata.Ecma335;
using System.Transactions;

// Practical 2
// AUTHOR: Oisin Quinn
// VERSION: 1
// DATE: 29.09.25
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a String:");
        string str = Console.ReadLine();
        Console.WriteLine("The sentance you inputted was: " + str);



        int count = 0;
        if (string.IsNullOrWhiteSpace(str))
            count = 0;

        for (int i = 0; i < str.Length; i++) {

            if (char.IsUpper(str[i]))
            {
                count++;
            }

        }

        Console.WriteLine("Number of words = " + count);

    }
}


