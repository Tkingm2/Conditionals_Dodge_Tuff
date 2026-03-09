using System.Transactions;

namespace Conditionals_Dodge_Tuff
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Asks user for a Whole Number and the it assigns to intger variable
            Console.WriteLine("Enter a whole number");
            int myWholeNum = Convert.ToInt32(Console.ReadLine());

            // Checks if positive or negtive
            if (myWholeNum >= 0)
            {
                Console.WriteLine($"{myWholeNum} is a positive number");
            }
            else
            {
                Console.WriteLine($"{myWholeNum} is a negative number");
            }

            // Checks if even or odd
            if (myWholeNum % 2 == 0)
            {
                Console.WriteLine($"{myWholeNum} is a even number");
            }
            else
            {
                Console.WriteLine($"{myWholeNum} is a odd number");
            }

            // Creates two more integer numbers
            int num1 = 8;
            int num2 = 84;

            // Gets first max 
            int firstMax = Math.Max(myWholeNum, num1);
            // Gets maximum number
            int max = Math.Max(firstMax, num2);

            // Prints max to console
            Console.WriteLine($"The maximum number of {myWholeNum}, {num1}, and {num2} is {max}!");

            // Asks user to enter a grade and assigns it to a char variable, grade
            Console.WriteLine("Enter a grade (A, B, C, D, F)!");
            char grade = Console.ReadKey().KeyChar;

            // Prints description based on grade value 
            switch (grade)
            {
                case 'A':
                    Console.WriteLine("\nSuper");
                    break;
                case 'B':
                    Console.WriteLine("\nGreat");
                    break;
                case 'C':
                    Console.WriteLine("\nGood");
                    break;
                case 'D':
                    Console.WriteLine("\nYou can Do Better");
                    break;
                case 'F':
                    Console.WriteLine("\nYou need to go back and study right NOW >:(");
                    break;
                default:
                    Console.WriteLine("\nYou did not enter a grade that wasn't provided");
                    break;
            }
        }
    }
}
