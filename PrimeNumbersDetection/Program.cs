namespace PrimeNumbersDetection
{
    internal class Program
    {
        static void Main(string[] args)
        {
           while (true) {
                Console.WriteLine("Enter a number to check if it's prime (or type 'exit' to quit):");
                var input = Console.ReadLine();
                if (input.ToLower() == "exit")
                    break;
                if (int.TryParse(input, out int number))
                {
                    if (IsPrime(number))
                    {
                        Console.WriteLine($"{number} is a prime number.");
                    }
                    else
                    {
                        Console.WriteLine($"{number} is not a prime number.");
                    }
                }
                else
                {
                    Console.WriteLine("Please enter a valid integer.");
                }
           }
        }

        static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}
