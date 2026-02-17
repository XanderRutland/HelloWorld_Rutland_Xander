using System;

namespace HelloWorld_Rutland_Xander
{

    
    internal class Program
    {

        static void Main(string[] args)
        {

            // Asks Question
            Console.WriteLine("What is your first name?");

            // This gets variable
            string firstName = Console.ReadLine();

            // Prints out Variable
            Console.WriteLine("Your first name is " + firstName);


            // Asks Question
            Console.WriteLine("Your is your last name? ");

            // This gets variable
            string lastName = Console.ReadLine();

            // Prints out variable
            Console.WriteLine("Your last name is " + lastName);

            //This runs everything togther
            Console.WriteLine("Hello " + firstName + lastName + "!");
        }
    }
}
