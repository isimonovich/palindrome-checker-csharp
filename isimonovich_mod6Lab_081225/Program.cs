using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace isimonovich_mod6Lab_081225
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Intro statement
            Console.WriteLine("This program checks the users input to see if it is a Palindrome");
            // Prompt user for input
            Console.WriteLine("Please enter a line of text");

            // Stores user input in "input"
            string input = Console.ReadLine();

            // Creates new queue FIFO 
            Queue<char> queue = new Queue<char>();

            // Loop through each character and keep in order
            foreach (char c in input)
            { 
                queue.Enqueue(c);
            }

            // Creates a forward version of the text
            string forward = "";
            foreach (char c in queue)
            { 
                forward += c;
            }

            // Backward string
            string backward = "";
            for (int i = forward.Length - 1; i >= 0; i--)
            {
                backward += forward[i];
            }

            // Loop to display if it is a palindrome
            if (forward.Equals(backward, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("This Is A Palindrome");
            }
            else
            {
                Console.WriteLine("This Is Not A Palindrome");
            }

            Console.WriteLine("Press any key to continue.");
            Console.ReadKey();
        }
    }
}
