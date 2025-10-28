using System;


namespace Ifstatements_in_C_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Define a variable that holds your age
            int age = 20;

            // 2. Use an if-statement to check if you are eligible to vote
            if (age >= 18)
            {
                // 3. Print a message indicating whether you can vote or not
                Console.WriteLine("You are eligible to vote!");
            }
            else
            {
                Console.WriteLine("You are not eligible to vote yet.");
            }
    
}
