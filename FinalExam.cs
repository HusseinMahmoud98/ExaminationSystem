using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem
{
    internal class FinalExam : Exam
    {
        public List<QuestionTrueFalse> TrueFalses { get; set; }

        public FinalExam(int numberOfQuestions) : base(numberOfQuestions)
        {

        }

        public override void startExam()
        {
            //Initializing the requrired variables
            int userAnswerId;
            List<string> userAnswerText = new List<string>();
            int Grade = 0;
            int totalGrade = 0;
            bool isParsed;
            TimeSpan startTime = DateTime.Now.TimeOfDay;

            //Displaying the body of the question and the answer
            for (int i = 0; i < Questions.Count; i++)
            {
                Console.WriteLine($"Question {i+1}");

                Console.WriteLine(Questions[i].Body);


                for (int j = 0; j < Questions[i].Answers.Count; j++)
                {
                    Console.WriteLine(Questions[i].Answers[j].AnswerText);
                }

                do
                {
                    isParsed = int.TryParse(Console.ReadLine(), out userAnswerId);   
                }while (!isParsed || userAnswerId<=0 || userAnswerId > Questions[i].Answers.Count);
                
                userAnswerText.Add(Questions[i].Answers[userAnswerId - 1].AnswerText);


                if (userAnswerId == Questions[i].RightAnswerId)
                {
                    Grade += Questions[i].Mark;
                }

                totalGrade += Questions[i].Mark;

                Console.WriteLine();

            }


            Console.Clear();

            for (int i = 0; i < Questions.Count; i++)
            {
                Console.WriteLine(Questions[i].Body);
                Console.WriteLine($"You answer: {userAnswerText[i]}");
                Console.WriteLine($"Correct answer: {Questions[i].Answers[Questions[i].RightAnswerId - 1].AnswerText}");

            }

            Console.WriteLine($"Grade is {Grade} out of {totalGrade}");
            Console.WriteLine($"Time = {DateTime.Now.TimeOfDay - startTime}");

            Console.WriteLine("Thank You!");
        }
    }
}
