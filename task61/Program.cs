using System;
using System.Collections.Generic;
using System.Threading;

namespace ExaminationSystem
{
    
    public enum QuestionLevel
    {
        Easy = 1,
        Medium,
        Hard
    }

    
    public abstract class Question
    {
        public string Header { get; set; }
        public int Marks { get; set; }
        public QuestionLevel Level { get; set; }

        public abstract void Display();
        public abstract bool CheckAnswer(string answer);
    }

    
    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public override void Display()
        {
            Console.WriteLine(Header);
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }

        public override bool CheckAnswer(string answer)
        {
            return (answer == "1" && CorrectAnswer) ||
                   (answer == "2" && !CorrectAnswer);
        }
    }

   
    public class ChooseOneQuestion : Question
    {
        public string[] Choices { get; set; } = new string[4];
        public int CorrectChoice { get; set; }

        public override void Display()
        {
            Console.WriteLine(Header);
            for (int i = 0; i < Choices.Length; i++)
                Console.WriteLine($"{i + 1}. {Choices[i]}");
        }

        public override bool CheckAnswer(string answer)
        {
            return answer == CorrectChoice.ToString();
        }
    }

    
    public class MultipleChoiceQuestion : Question
    {
        public string[] Choices { get; set; } = new string[4];
        public string CorrectAnswers { get; set; }

        public override void Display()
        {
            Console.WriteLine(Header);
            for (int i = 0; i < Choices.Length; i++)
                Console.WriteLine($"{i + 1}. {Choices[i]}");
        }

        public override bool CheckAnswer(string answer)
        {
            return answer == CorrectAnswers;
        }
    }


    public class DoctorMode
    {
        private List<Question> QuestionBank;

        public DoctorMode(List<Question> questionBank)
        {
            QuestionBank = questionBank;
        }

        public void Start()
        {
            int option;
            do
            {
                Console.Clear();
                Console.WriteLine("===== Doctor Mode =====");
                Console.WriteLine("1. Add Question");
                Console.WriteLine("2. Back");
                Console.Write("Choice: ");
                option = int.Parse(Console.ReadLine());

                if (option == 1)
                    AddQuestion();

            } while (option != 2);
        }

        private void AddQuestion()
        {
            Console.Clear();
            Console.WriteLine("1. True / False");
            Console.WriteLine("2. Choose One");
            Console.WriteLine("3. Multiple Choice");
            Console.Write("Type: ");
            int type = int.Parse(Console.ReadLine());

            Console.Write("Level (1-Easy, 2-Medium, 3-Hard): ");
            QuestionLevel level = (QuestionLevel)int.Parse(Console.ReadLine());

            Console.Write("Header: ");
            string header = Console.ReadLine();

            Console.Write("Marks: ");
            int marks = int.Parse(Console.ReadLine());

            if (type == 1)
            {
                TrueFalseQuestion q = new TrueFalseQuestion
                {
                    Header = header,
                    Level = level,
                    Marks = marks
                };

                Console.Write("Correct Answer (1-True, 2-False): ");
                q.CorrectAnswer = Console.ReadLine() == "1";
                QuestionBank.Add(q);
            }
            else if (type == 2)
            {
                ChooseOneQuestion q = new ChooseOneQuestion
                {
                    Header = header,
                    Level = level,
                    Marks = marks
                };

                for (int i = 0; i < 4; i++)
                {
                    Console.Write($"Choice {i + 1}: ");
                    q.Choices[i] = Console.ReadLine();
                }

                Console.Write("Correct Choice: ");
                q.CorrectChoice = int.Parse(Console.ReadLine());
                QuestionBank.Add(q);
            }
            else if (type == 3)
            {
                MultipleChoiceQuestion q = new MultipleChoiceQuestion
                {
                    Header = header,
                    Level = level,
                    Marks = marks
                };

                for (int i = 0; i < 4; i++)
                {
                    Console.Write($"Choice {i + 1}: ");
                    q.Choices[i] = Console.ReadLine();
                }

                Console.Write("Correct Answers (ex: 1,3): ");
                q.CorrectAnswers = Console.ReadLine();
                QuestionBank.Add(q);
            }

            Console.WriteLine("Question Added ✔");
            Thread.Sleep(1000);
        }
    }

   
    public class StudentMode
    {
        private List<Question> QuestionBank;

        public StudentMode(List<Question> questionBank)
        {
            QuestionBank = questionBank;
        }

        public void Start()
        {
            Console.Clear();
            Console.WriteLine("===== Student Mode =====");
            Console.WriteLine("1. Practical Exam (Half)");
            Console.WriteLine("2. Final Exam (All)");
            Console.Write("Choice: ");
            int examType = int.Parse(Console.ReadLine());

            Console.Write("Level (1-Easy, 2-Medium, 3-Hard): ");
            QuestionLevel level = (QuestionLevel)int.Parse(Console.ReadLine());

            List<Question> selected = new List<Question>();

            foreach (Question q in QuestionBank)
                if (q.Level == level)
                    selected.Add(q);

            if (examType == 1)
                selected = selected.GetRange(0, selected.Count / 2);

            RunExam(selected);
        }

        private void RunExam(List<Question> questions)
        {
            int totalMarks = 0;
            int result = 0;

            Console.Clear();
            Console.WriteLine("===== Exam Started =====\n");

            for (int i = 0; i < questions.Count; i++)
            {
                Console.WriteLine($"Question {i + 1}:");
                questions[i].Display();

                Console.Write("Your Answer: ");
                string answer = Console.ReadLine();

                totalMarks += questions[i].Marks;
                if (questions[i].CheckAnswer(answer))
                    result += questions[i].Marks;

                Console.WriteLine("----------------------");
            }

            Console.Clear();
            Console.WriteLine("===== Exam Finished =====");
            Console.WriteLine($"Your Result: {result} / {totalMarks}");
            Console.WriteLine("Returning to Main Menu...");

            Thread.Sleep(1000); 
        }
    }

    
    internal class Program
    {
        static List<Question> QuestionBank = new List<Question>();

        static void Main(string[] args)
        {
            DoctorMode doctor = new DoctorMode(QuestionBank);
            StudentMode student = new StudentMode(QuestionBank);

            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine("===== Main Menu =====");
                Console.WriteLine("1. Doctor Mode");
                Console.WriteLine("2. Student Mode");
                Console.WriteLine("3. Exit");
                Console.Write("Choice: ");
                choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                    doctor.Start();
                else if (choice == 2)
                    student.Start();

            } while (choice != 3);
        }
    }
}
