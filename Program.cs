using System;

namespace HelloWorld_Rutland_Xander
{

    
    internal class Program
    {

        static void Main(string[] args)
        {

            // Print out Variable
            Console.WriteLine("What is your first name?");

            // This gets variable
            string firstName = Console.ReadLine();

            Console.WriteLine("Your first name is " + firstName);


            // Print out Variable
            Console.WriteLine("Your is your last name? ");

            // This gets variable
            string lastName = Console.ReadLine();

            Console.WriteLine("Your last name is " + lastName);


            Console.WriteLine("Hello " + firstName + lastName + "!");
        }
    }
}
