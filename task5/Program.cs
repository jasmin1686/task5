

namespace task5
{
    public class Doctor
    {
        public Doctor(int id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public int id { get; set; }
        public string name { get; set; }
        public Exam CreatExam(Exam exam)
        {

            Console.WriteLine("Hello Doctor can you creatExam now");
            Console.WriteLine("How many qustion ");
            int numqustion = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < numqustion; i++)

            {
                Console.WriteLine($" Question: {i + 1} ");

                Console.Write("Enter the question level : ");
                string level = Console.ReadLine();


                Console.Write("Enter question type (T/F,MCQ): ");
                string Type = Console.ReadLine().ToUpper();

                Console.Write("Enter the question : ");
                string question = Console.ReadLine();

                Console.Write("Enter question Mark: ");
                int Mark = Convert.ToInt32(Console.ReadLine());

                List<string> choice = new();

                if (Type == "MCQ")
                {
                    for (int c = 0; c < 4; c++)
                    {
                        Console.Write($"Choice {c + 1}: ");
                        choice.Add(Console.ReadLine());
                    }
                }

                Console.Write("Enter the QuestionAnswer: ");
                string questionAnswer = Console.ReadLine();

                exam.Questions.Add(new Question(level, Type, question, Mark, questionAnswer, choice));
            }
            Console.WriteLine("Exam created successfully!");
            return exam;
        }
    }
        public class Student
        {
        public Student(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public int Id { get; set; }
            public string Name { get; set; } = "";
            
            public void TakeExam(Exam exam)
            {
                
                if (exam.Questions.Count == 0)
                {
                    Console.WriteLine("No exam available. Ask a doctor to create one first.");
                    return;
                }
                Console.WriteLine("\n------ Start Exam ------");
                foreach (var question in exam.Questions)
                {
                    Console.WriteLine($"\nQuestion ( Level:{question.Level} , Type:{question.Type} , Mark:{question.Mark}) The question is : {question.question}");

                    if (question.Choice.Count > 0)
                    {
                        Console.WriteLine("Choice:");
                        for (int i = 0; i < question.Choice.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {question.Choice[i]}");
                        }
                    
                    }

                    Console.Write("Your answer: ");
                    string answer = Console.ReadLine();
                    if (answer == question.questionAnswer)
                    {
                        Console.WriteLine(" Your answer is Correct");
                    }
                    else
                    {
                        Console.WriteLine($" Your answer not Correct , answer is: {question.questionAnswer}");
                    }
                }
                Console.WriteLine("\n------Exam Finished Good luck------");

            }

        }
        public class Question
        {
            public Question(string level, string type, string question, int mark, string questionAnswer , List<string> choice)
            {
                Level = level;
                Type = type;
                this.question = question;
                Mark = mark;
                this.questionAnswer = questionAnswer;
                Choice = choice;
            }

           

            public string Level { get; set; }
            public string Type { get; set; }
            public string question { get; set; }
            public int Mark { get; set; }
            public string questionAnswer { get; set; }
            public List<string> Choice { get; set; }


        }
        public class Exam
        {


            public List<Question> Questions = new List<Question>();


        }

        internal class Program
        {
            static void Main(string[] args)
            {
               
                
                 Doctor doctor1 = new Doctor(1, "Dr:M");
                Exam exam = new Exam();
                doctor1.CreatExam(exam);

                Console.WriteLine("now start exam");
                Student student1 = new Student(1,"j");
              student1.TakeExam(exam);
                   

                
            }
        }
}

