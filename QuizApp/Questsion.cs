namespace QuizApp
{
    internal partial class Program
    {
        public class Question
        {
            public string QuestionText { get; set; }
            public string[] Answers { get; set; }
            public int CurrectAnswerIndex { get; set; }
            public Question(string quetiontext, string[] answers,int currectAnswerIndex)
            {
                QuestionText = quetiontext;
                Answers = answers;
                CurrectAnswerIndex = currectAnswerIndex;
            }
            public bool ValidateAnswer(int choice)
            {
                return CurrectAnswerIndex == choice;
            }
        }
    }
}