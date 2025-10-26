using System;
using System.Text.RegularExpressions;


namespace Coding.Exercise
{
    class Program
    {
        static void Main()
        {
            Console.Write("Enter your formula to calculate (eg 15 + 2): ");
            string? input = Console.ReadLine();
            MatchCollection matches = Regex.Matches(input, @"\d+");

            if (input.Contains("+"))
            {
                Console.WriteLine("You are wanting to perform addition");
                int num1 = int.Parse(matches[0].Value);
                int num2 = int.Parse(matches[1].Value);
                int sum = num1 + num2;
                Console.WriteLine($"The sum of {num1} and {num2} is {sum}");
            }
            else if (input.Contains("-"))
            {
                Console.WriteLine("You are wanting to perform subtraction");
                int num1 = int.Parse(matches[0].Value);
                int num2 = int.Parse(matches[1].Value);
                int sum = num1 - num2;
                Console.WriteLine($"The difference of {num1} and {num2} is {sum}");
            }
            else if (input.Contains("*"))
            {
                Console.WriteLine("You are wanting to perform multiplication");
                int num1 = int.Parse(matches[0].Value);
                int num2 = int.Parse(matches[1].Value);
                int sum = num1 * num2;
                Console.WriteLine($"The product of {num1} and {num2} is {sum}");
            }
            else if (input.Contains("/"))
            {
                Console.WriteLine("You are wanting to perform division");
                float num1 = float.Parse(matches[0].Value);
                float num2 = float.Parse(matches[1].Value);
                float sum = num1 / num2;
                Console.WriteLine($"The quotent of {num1} and {num2} is {sum}");
            }
            else if (input.Contains("%"))
            {
                Console.WriteLine("You are wanting to find the modulus");
                int num1 = int.Parse(matches[0].Value);
                int num2 = int.Parse(matches[1].Value);
                int sum = num1 % num2;
                Console.WriteLine($"The remainder of {num1} and {num2} is {sum}");
            }
            else
            {
                Console.WriteLine("You need to enter a valid mathmatical equation");
            }

            Console.ReadKey();
        }
    }
}
