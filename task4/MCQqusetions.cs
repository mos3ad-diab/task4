namespace task4
{
    class MCQqusetions : question
    {
        public string[] choices { get; set; }
        public MCQqusetions(string body, int degree, string answer, string[] choices) : base(body, degree, answer)
        {
            this.choices = choices;
        }
    }
}
