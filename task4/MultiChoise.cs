using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task4
{
    internal class MultiChoise : question
    {
        public string[] choices { get; set; }
        public string answer2 { get; set; }
        public MultiChoise(string body, int degree, string answer,string answer2, string[] choices) : base(body, degree, answer)
        {
            this.answer2 = answer2;
            this.choices = choices;
        }
    }
}
