using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem
{
    enum TypeQuestion
    {
        MCQ,
        TrueOrFalse
    }

    internal abstract class Question
    {
        //private fields
        private string header;
        private string body;
     


        public string Header
        {
            get
            {
                return header;
            }
            set
            { 
                header = value is not null? value:"";
            }
        }

        public string Body
        {
            get
            {
                return body; ;
            }
            set
            {
                body = value is not null ? value : "";
            }
        }

        public int Mark
        {
            get; set;
        }

        public List<Answers> Answers { get; set; }
        public int RightAnswerId { get; set; }

        public Question() 
        {
            Answers = new List<Answers>();    
        }

        public override string ToString()
        {
            return $"Header:{Header}\n Body: {Body}, Mark: {Mark}";
        }
    }
}
