using System;
using System.Collections.Generic;
using System.Text;

namespace testSystem.classes
{
    public class Test
    {
        short numberOfQuestions;
        List<String> questions = new List<String>();
        List<int> answers = new List<int>();
        List<string> operations = new List<string>() { "+", "-", "*", "/", "**", "%" };



        public void generateQuestions(short numberOfQuestions)
        {
            this.numberOfQuestions = numberOfQuestions;
            Random rand = new Random();
            for (int i = 0; i < numberOfQuestions; i++)
            {
                int num1 = rand.Next(1, 101);
                int num2 = rand.Next(1, 101);
                string operation = operations[rand.Next(operations.Count)];
                string question = $"{num1} {operation} {num2} = ?";
                questions.Add(question);
                int answer = operation switch
                {
                    "+" => num1 + num2,
                    "-" => num1 - num2,
                    "*" => num1 * num2,
                    "/" => num2 != 0 ? num1 / num2 : 0,
                    "**" => (int)Math.Pow(num1, num2),
                    "%" => num1 % num2,
                    _ => 0,
                };
                answers.Add(answer);
            }
        }

        public void startTest()
        {
            int score = 0;
            for (int i = 0; i < numberOfQuestions; i++)
            {
                Console.WriteLine(questions[i]);
                string userInput = Console.ReadLine();
                if (int.TryParse(userInput, out int userAnswer))
                {
                    if (userAnswer == answers[i])
                    {
                        Console.WriteLine("Correct!");
                        score++;
                    }
                    else
                    {
                        Console.WriteLine($"Wrong! The correct answer is {answers[i]}");
                    }
                }
                else
                {
                    Console.WriteLine($"Invalid input! The correct answer is {answers[i]}");
                }
            }
            Console.WriteLine($"Test completed! Your score is {score} out of {numberOfQuestions}");

        }
    }
}
