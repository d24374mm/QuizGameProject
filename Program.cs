namespace QuizGameProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] questions = new string[3]
            {

                "1. what is the capital of italy?",
                "2. what is the red planet ?",
                "3. what is the largest animal?"
            };
            string[] answears = new string[3]
            {
                "Rome",
                "mars",
                "whale"
            };
            int correctAnswer = 0;
            Console.WriteLine("welcome to game");
            Console.WriteLine("------------------------------");
            Console.WriteLine("please answer the following question:");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(questions[i]);
                string userAnswer = Console.ReadLine();
                try
                {
                    bool result = IstheAnswerCorrect(userAnswer, answears[i]);

                    if (result == true)
                    {
                        Console.WriteLine("correct answer ");
                        correctAnswer++;
                    }
                    else
                    {
                        Console.WriteLine($"sorry,incorrect answer ,the correct answer is {answears[i]}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);


                }

            }
            Console.WriteLine($"your score is {correctAnswer} of 3");
            Console.WriteLine("quiz completed,thank you for playing");
        }
        
        private static bool IstheAnswerCorrect(string userInput, string correctAnswer)
        {
            if (string.IsNullOrEmpty(userInput))
            {
                throw new Exception("answer can't be empty");
            }
            //answer is right
            if (userInput == correctAnswer)
            {
              return true;
            }
            else
            {
                return false;
            }
        }
    }
}
