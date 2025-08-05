using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace ExaminationSystem
{
    enum TypeExam
    {
        Practical,
        Final
    };

    internal abstract class Exam
    {
        public List<Question> Questions { get; set; }

        public int Time {  get; set; }

        public int NumberOfQuestions { get; set; }

        public Exam(int numberOfQuestions) 
        {
            Questions = new List<Question>();
            NumberOfQuestions = numberOfQuestions;
        }

        public abstract void startExam();


        public override string ToString()
        {
            return $"Time ={Time} mins, Number of Questions =  {NumberOfQuestions} questions)";
        }
    }

    
}
