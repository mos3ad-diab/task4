using System.ComponentModel.Design;
using System.Threading.Channels;

namespace task4
{

    class QuestionList
    {
        

        public List<MCQqusetions> mcqQuestions = new List<MCQqusetions>();

        public List<TrueOrFalseQuestion> trueOrFalseQuestions = new List<TrueOrFalseQuestion>();
        public List<MultiChoise> multiChoiseQuestions = new List<MultiChoise>();

      

        public void AddMCQQuestion(MCQqusetions q)
        {
            mcqQuestions.Add(q);
        }

        public void AddTrueOrFalseQuestion(TrueOrFalseQuestion q)
        {
            trueOrFalseQuestions.Add(q);
        }

        public void AddMultiChoiseQuestion(MultiChoise q)
        {
            multiChoiseQuestions.Add(q);
        }

        public string getTOR_Question(TrueOrFalseQuestion q)
        {
            return $"{q.body}\n(True / False)";
        }

        public string getMCQ_Question(MCQqusetions q)
        {
            return $"{q.body}\n1.{q.choices[0]}\n2.{q.choices[1]}\n3.{q.choices[2]}\n4.{q.choices[3]}";
        }

        public string getMultiChoise_Question(MultiChoise q)
        {
            return $"{q.body}\n1.{q.choices[0]}\n2.{q.choices[1]}\n3.{q.choices[2]}\n4.{q.choices[3]}\n5.{q.choices[4]}";
        }



    }
    internal class Program
    {
        
        static void Main(string[] args)
        {
            QuestionList questionList = new QuestionList();

            Console.WriteLine("how many qustion do you want");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Type of quistion you want?");
                Console.WriteLine("1.true or false qusetion");
                Console.WriteLine("2.Choise one qusetion");
                Console.WriteLine("3.Multiple Choise qusetion");
                Console.WriteLine("choose (1/2/3)");
                int type = int.Parse(Console.ReadLine());

                if (type == 1)
                {
                    Console.WriteLine("add qustion:");
                    string body = Console.ReadLine();
                    Console.WriteLine("add mark");
                    int degree = int.Parse(Console.ReadLine());
                    Console.WriteLine("true or false");
                    string answer = Console.ReadLine();
                    answer.ToUpper();
                    TrueOrFalseQuestion tofQuestion = new TrueOrFalseQuestion(body, degree, answer);

                    questionList.AddTrueOrFalseQuestion(tofQuestion);


                }
                else if (type == 2)
                {
                    Console.WriteLine("add qustion:");
                    string body = Console.ReadLine();
                    Console.WriteLine("add mark");
                    int degree = int.Parse(Console.ReadLine());
                    
                    Console.Write("add choise 1: ");
                    string choice1 = Console.ReadLine();
                    Console.Write("add choise 2: ");
                    string choice2 = Console.ReadLine();
                    Console.Write("add choise 3: ");
                    string choice3 = Console.ReadLine();
                    Console.Write("add choise 4: ");
                    string choice4 = Console.ReadLine();

                    Console.WriteLine("add answer");
                    string answer = Console.ReadLine();

                    string[] choices = new string[] { choice1, choice2, choice3, choice4 };
                    MCQqusetions mcqQuestion = new MCQqusetions(body, degree, answer, choices);

                    questionList.AddMCQQuestion(mcqQuestion);



                }
                else if (type == 3)
                {
                    Console.WriteLine("add qustion:");
                    string body = Console.ReadLine();
                    Console.WriteLine("add mark");
                    int degree = int.Parse(Console.ReadLine());

                    Console.Write("add choise 1: ");
                    string choice1 = Console.ReadLine();
                    Console.Write("add choise 2: ");
                    string choice2 = Console.ReadLine();
                    Console.Write("add choise 3: ");
                    string choice3 = Console.ReadLine();
                    Console.Write("add choise 4: ");
                    string choice4 = Console.ReadLine();
                    Console.Write("add choise 5: ");
                    string choice5 = Console.ReadLine();

                    Console.Write("add first answer");
                    string answer1 = Console.ReadLine();
                    Console.Write("add second answer");
                    string answer2 = Console.ReadLine();

                    string[] choices = new string[] { choice1, choice2, choice3, choice4,choice5 };

                    MultiChoise multiChoiseQuestion = new MultiChoise(body, degree, answer1, answer2, choices);
                    questionList.AddMultiChoiseQuestion(multiChoiseQuestion);



                }
            }

            Console.WriteLine("============exam started==============");
            Console.WriteLine($"number of questions : {n}");
            Console.WriteLine("Good luck!");
            int final_degree = 0;
            if (questionList.trueOrFalseQuestions != null)
            {
                for (int i = 0; i < questionList.trueOrFalseQuestions.Count; i++)
                {
                    Console.WriteLine(questionList.getTOR_Question(questionList.trueOrFalseQuestions[i]));
                    
                    string std_answer = Console.ReadLine().ToLower();
                    if( std_answer == questionList.trueOrFalseQuestions[i].answer)
                    {
                        final_degree += questionList.trueOrFalseQuestions[i].degree;
                    }


                }
            }

            if(questionList.mcqQuestions!=null)
            {
                for(int i=0;i<questionList.mcqQuestions.Count;i++)
                {
                    Console.WriteLine(questionList.getMCQ_Question(questionList.mcqQuestions[i]));
                    int std_answer = Convert.ToInt32(Console.ReadLine());
                    if(std_answer== Convert.ToInt32(questionList.mcqQuestions[i].answer))
                    {
                        final_degree += questionList.mcqQuestions[i].degree;
                    }
                }
            }

            if(questionList.multiChoiseQuestions != null)
            {
                for(int i=0; i<questionList.multiChoiseQuestions.Count;i++)
                {
                    Console.WriteLine(questionList.getMultiChoise_Question(questionList.multiChoiseQuestions[i]));
                    int std_answer1= Convert.ToInt32(Console.ReadLine());
                    int std_answer2 = Convert.ToInt32(Console.ReadLine());
                    if ((std_answer1 == Convert.ToInt32(questionList.multiChoiseQuestions[i].answer)&& std_answer2 == Convert.ToInt32(questionList.multiChoiseQuestions[i].answer2))||(std_answer1 == Convert.ToInt32(questionList.multiChoiseQuestions[i].answer2)&& std_answer2 == Convert.ToInt32(questionList.multiChoiseQuestions[i].answer)))
                    {
                        final_degree+= questionList.multiChoiseQuestions[i].degree;
                    }
                }

            }

            Console.WriteLine($"your final degree is : {final_degree}");


        }
    }
}
