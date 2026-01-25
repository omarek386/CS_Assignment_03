using testSystem.classes;

namespace testSystem
{
    internal class Program
    {
        static void Main()
        {
            
            #region system configrations
            var user = new User() { userName = "admin", password = "admin" };
            var numberOfTries = 3; 
            #endregion

            #region welcome message
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("Welcome to Omar Random Mathmatical Test System");
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("Warning: This system is for authorized users only.");
            Console.WriteLine("Warning: The answers are Integers only.");
            #endregion


            while (numberOfTries > 0) {

                var credentials = user.ligonIn();

                #region login succesfuly
                if (credentials)
                {
                    while (true)
                    {
                        try
                        {
                            var test = new Test();
                            Console.WriteLine("Enter the number of questions:");
                            var numberOfQuestions = short.Parse(Console.ReadLine());
                            test.generateQuestions(numberOfQuestions);
                            test.startTest();
                            continue;
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("An error occurred while generating the test.");
                            throw;
                        } 
                    }
                } 
                #endregion

                #region wrong credentials
                else
                {
                    numberOfTries--;
                    Console.WriteLine($"Invalid credentials. You have {numberOfTries} tries left.");
                    if (numberOfTries == 0)
                    {
                        Console.WriteLine("No more tries left. Exiting the system.");

                    }
                } 
                #endregion



            }

        }
    }
}
