using System.Globalization;

namespace task4
{
    class question
    {
        public question(string body, int degree, string answer)
        {
            this.body = body;
            this.degree = degree;
            this.answer = answer;
        }

        public string body { get; set; }
        public int degree { get; set; }
        public string answer { get; set; }

        
        


    }
}
