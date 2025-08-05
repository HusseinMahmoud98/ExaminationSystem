namespace ExaminationSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TypeExam t_exam;
            int numberOfQuestions, timeInMin;
            bool isParsed;
            List<string> userAnswerText = new List<string>();
            Subject subject = new Subject();
            Exam exam;
            
            do
            {
                Console.Write("Enter the type of the exam  (practical, final): ");
            }
            while (!Enum.TryParse(Console.ReadLine(), true, out t_exam));


            do
            {
                Console.Write("Enter the number of questions: ");
                isParsed = int.TryParse(Console.ReadLine(), out numberOfQuestions);

            }while (!isParsed || numberOfQuestions<=0);


            do
            {
                Console.Write("Enter the time of the exam (from 30 mins to 180 mins): ");
                isParsed = int.TryParse(Console.ReadLine(), out timeInMin);
            }
            while (!(isParsed && timeInMin >=30 && timeInMin <=180));

      
            if (t_exam == TypeExam.Practical)
            {
                exam = new PracticalExam(numberOfQuestions);
            }

            else
            {
                exam = new FinalExam(numberOfQuestions);
            }

            exam.Time = timeInMin;

            subject.createExam(exam);

            Console.Clear();

            subject.Exam.startExam();


        }
    }
}
