namespace QuizApp
{
    internal partial class Program
    {
        public class Quiz
        {
            private Question[] _question;
            private int _score;
            public Quiz(Question[] question)
            {
                this._question = question;
                _score = 0;
            }
            public void StartQuiz()
            {
                Console.WriteLine("Welcome to the Quiz!");
                int questionnumber = 1;
                foreach (Question question in _question)
                {
                    Console.WriteLine($"Question {questionnumber++}: ");
                    DisplayQuestsion(question);
                    int userchoice = GetUserChoice();
                    if (question.ValidateAnswer(userchoice))
                    {
                        Console.WriteLine("Correct!");
                        _score++;
                    }
                    else
                    {
                        Console.WriteLine("Wrong! " +
                       $"The correct answer is : {question.Answers[question.CurrectAnswerIndex] } ");
                    }
                }
                DisplayResults();
            }
            private void DisplayResults()
            {
                Console.WriteLine("The Quiz is finished, here is your results:");
                Console.WriteLine($"_{_score} correct out of {_question.Length}");

                double percentage = (double) _score / _question.Length * 100;

                string formattedpercentage = percentage.ToString("0.00") + "%";

                if (percentage >= 80)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("_Excellent work!");
                    Console.WriteLine(formattedpercentage);
                }
                else if (percentage >= 50) 
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("_Good effort!");
                    Console.WriteLine(formattedpercentage);
                }
                else if (percentage <= 50)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("_You need to try harder!");
                    Console.WriteLine(formattedpercentage);
                }
                Console.ResetColor();
            }
            private void DisplayQuestsion(Question question)
            {
                Console.WriteLine(question.QuestionText);

                for (int i = 0; i < question.Answers.Length; i++ )
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write(i + 1);
                    Console.ResetColor();
                    Console.WriteLine($".{question.Answers[i]}");
                }
            }
            private int GetUserChoice()
            {
                Console.Write("Your answer number: ");
                string input = Console.ReadLine();
                int choice = 0;
                while (!int.TryParse(input, out choice) || choice < 1 || choice > 4)
                {
                    Console.WriteLine("Invalid answer. the answer should be between 1 and 4");
                    input = Console.ReadLine();
                }
                return choice - 1;
            }
        }
    }
}