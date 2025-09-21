namespace QuizApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Question[] questions = new Question[]
            {
                new Question(
                "What is the capital of Germany?", 
                new string[] {"Berlin", "Paris", "London", "Madrid" },
                0
                ),
                new Question(
                "What is 2+2?",
                new string[] {"6", "8", "4", "2" },
                2
                ),
                new Question(
                "Who wrote Hamlet?",
                new string[] {"Goethe", "Austen", "Shakespear", "Dickens" },
                2
                )
            };  

            Quiz myQuiz = new Quiz(questions);

            myQuiz.StartQuiz();

            Console.ReadKey();
        }
    }
}
