namespace QuizApp
{
    internal partial class Program
    {
        private static void Main(string[] args)
        {
            Question[] questions = new Question[]
            {
                new Question
                (
                "What is the capital of Germany?",
                new string[] {"Paris", "Berlin", "Madrid","London"},
                1
                ),
                new Question 
                (
                    "What is 2x3?", 
                new string[] {"3","5","4","6" }, 
                3
                ),
                new Question 
                (
                    "Which planet is made of gas?", 
                new string[] {"Mars","Mercury","Saturn","Earth"}, 
                2),
                new Question 
                (
                    "In which continent is Mt.Everst located?", 
                new string[] {"Asia", "Europe", "Oceania", "Africa"},
                0
                ),
                new Question 
                (
                    "In which direction does the sun set?", 
                new string[] {"North", "East", "West", "South"}, 
                2
                )
            };
            Quiz myquiz = new Quiz(questions);
            myquiz.StartQuiz();
            Console.ReadLine();
        }
    }
}