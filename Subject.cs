using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem
{
    internal class Subject
    {
        private int id;
        private string name;


        //Class Properties
        #region Subject Properties
        public int Id 
        { 
            get
            {
                return id;
            }

            set
            {
                id = value > 0 ? value:1;
            }
        }
        public string Name
        {
            get
            {
                return name;
            } 
            set
            {
                name = (value is not null) ? value : "";
            }
        }

        public Exam Exam { get; set; } 
        #endregion


        public void createExam(Exam exam)
        {
            if (exam is not null)
            {
                Exam = exam;
                int userInput;
                string? str_answer;
                bool isParsed;
                TypeQuestion t_question;

                if (exam is FinalExam)
                {
                    for (int i = 0; i < exam.NumberOfQuestions; i++)
                    {
                        Question question;

                        do
                        {
                            Console.WriteLine("Please enter the type of question ( MCQ or TrueOrFalse)");
                        } while (!Enum.TryParse(Console.ReadLine(), true, out t_question));

                        if (t_question == TypeQuestion.MCQ)
                        {
                            question = new QuestionMCQ();

                            do
                            {
                                Console.WriteLine("Please enter the question marks where marks is greater than 0");
                                isParsed = int.TryParse(Console.ReadLine(), out userInput);
                            } while (!isParsed || userInput <= 0);

                            question.Mark = userInput;

                            do
                            {
                                Console.Write($"Please enter the body of question number {i + 1}: ");

                                question.Body = Console.ReadLine();
                            } while (question.Body is null);



                            for (int j = 0; j < 3; j++)
                            {
                                do
                                {
                                    Console.Write($"Please enter choice number {j + 1}: ");

                                    str_answer = Console.ReadLine();

                                } while (str_answer is null);

                                question.Answers.Add(new Answers(j + 1, str_answer));
                            }


                            Console.WriteLine("------------------------------------------------");
                            do
                            {
                                Console.Write("Please enter the right answerId: ");
                                isParsed = int.TryParse(Console.ReadLine(), out userInput);
                            } while (!((isParsed) && (userInput > 0) && (userInput <= question.Answers.Count)));

                            question.RightAnswerId = userInput;



                        }

                        else
                        {
                            question = new QuestionTrueFalse();

                            Console.Write("Please enter the question marks: ");



                            int.TryParse(Console.ReadLine(), out userInput);
                            question.Mark = userInput;


                            do
                            {
                                Console.Write($"Please enter the body of question {i + 1}: ");
                                question.Body = Console.ReadLine();
                            } while (question.Body is null);


                            question.Answers.Add(new Answers(1, "True"));
                            question.Answers.Add(new Answers(2, "False"));

                            Console.WriteLine("------------------------------------------------");

                            do
                            {
                                Console.Write("Please enter the right answerId\n 1: True->1\n2: False->2: ");
                                isParsed = int.TryParse(Console.ReadLine(), out userInput);

                            } while (!(isParsed && userInput > 0 && userInput <= 2));

                            question.RightAnswerId = userInput;

                        }

                        exam.Questions.Add(question);

                        Console.WriteLine("======================================================");
                    }
                }


                else if (exam is PracticalExam)
                {
                    for (int i = 0; i < exam.NumberOfQuestions; i++)
                    {
                        Question question = new QuestionMCQ();

                        do
                        {
                            Console.WriteLine("Please enter the body of question: ");
                            question.Body = Console.ReadLine();
                        } while (question.Body is null);


                        for (int j = 0; j < 3; j++)
                        {
                            do
                            {
                                Console.Write($"Please enter choice number {j + 1}: ");
                                str_answer = Console.ReadLine();
                            }while (str_answer is null);

                            question.Answers.Add(new Answers(j + 1, str_answer));

                        }

                        Console.WriteLine("------------------------------------------------");

                        

                        do
                        {
                            Console.Write("Please enter the right answer Id: ");
                            isParsed = int.TryParse(Console.ReadLine(), out userInput);
                        }while (!isParsed || userInput <= 0 || userInput > question.Answers.Count);

                        question.RightAnswerId = userInput;

                        exam.Questions.Add(question);

                        Console.WriteLine("======================================================");


                    }
                }
            }
        }

        public override string ToString()
        {
            return $"Id = {Id}, Name = {Name}";
        }

    }
}
