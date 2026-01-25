namespace FizzBuzzGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter a number to play FizzBuzz (or type 'exit' to quit):");
                var input = Console.ReadLine();

                if (input.ToLower() == "exit")
                    break;

                if (int.TryParse(input, out int number))
                {
                    fizzBuzz(number);
                }
                else
                {
                    Console.WriteLine("Please enter a valid integer.");
                }
            }
        }

        static void fizzBuzz(int number)
        {
            for (int i = 1; i <= number; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if (i % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (i % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(i);
                }
            }
        }
    } 
}

