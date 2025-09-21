//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace QuizApp
{
    internal class Question
    {
        public string QuestionText { get; set; }

        public string[] Answers { get; set; }

        public int CorrectAnswerIndex { get; set; }

        public Question(string questionText, string[] answer, int correctAnswerIndex)
        {
            QuestionText = questionText;
            Answers = answer;
            CorrectAnswerIndex = correctAnswerIndex;
            
        }

        public bool IsCorrectAnswer (int choice)
        {
            return CorrectAnswerIndex == choice;
        }



    }
}
