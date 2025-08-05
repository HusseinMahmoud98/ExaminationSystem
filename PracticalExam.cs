using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int numberOfQuestions) : base(numberOfQuestions)
        {
        }

       

        public override void startExam()
        {
            int userAnswerId;
            bool isParsed;
            List<string> userAnswerText = new List<string>();
            TimeSpan startTime = DateTime.Now.TimeOfDay;


            for (int i = 0; i < Questions.Count; i++)
            {
                Console.WriteLine(Questions[i].Body);


                for (int j = 0; j < Questions[i].Answers.Count; j++)
                {
                    Console.WriteLine(Questions[i].Answers[j].AnswerText);
                }

                do
                {
                    isParsed = int.TryParse(Console.ReadLine(), out userAnswerId);  
                }
                while (!isParsed || userAnswerId<=0 && userAnswerId >3);

                
                userAnswerText.Add(Questions[i].Answers[userAnswerId - 1].AnswerText);

            }


            Console.Clear();

            for (int i = 0; i < Questions.Count; i++)
            {
                Console.WriteLine(Questions[i].Body);
                Console.WriteLine($"Correct answer: {Questions[i].Answers[Questions[i].RightAnswerId - 1].AnswerText}");

            }

            Console.WriteLine($"Time  = {DateTime.Now.TimeOfDay - startTime}");
           

            Console.WriteLine("Thank You!");
        }
    }
}
