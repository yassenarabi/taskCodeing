namespace taskCodeing
{
    public enum QuestionLevel
    {
        Easy,
        Medium,
        Hard
    }

    public abstract class Question
    {
     
        public int Id { get; set; }
        public string Header { get; set; }
        public int Marks { get; set; }

      
        public QuestionLevel Level { get; set; }

        public string Type { get; set; }

        public Question(int id, string header, int marks, QuestionLevel level, string type)
        {
            Id = id;
            Header = header;
            Marks = marks;
            Level = level;
            Type = type;
        }

        public abstract void Display();
        public abstract bool CheckAnswer(string userAnswer);
    }

    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public TrueFalseQuestion(int id, string header, int marks, QuestionLevel level, bool correctAnswer)
            : base(id, header, marks, level, "TrueFalse")
        {
            CorrectAnswer = correctAnswer;
        }

        public override void Display()
        {
            Console.WriteLine($"\n[True/False] ({Level}) - {Marks} marks");
            Console.WriteLine(Header);
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }

        public override bool CheckAnswer(string userAnswer)
        {
            if (int.TryParse(userAnswer, out int choice) && (choice == 1 || choice == 2))
            {
                bool userBool = choice == 1;
                return userBool == CorrectAnswer;
            }
            return false;
        }
    }

    public class ChooseOneQuestion : Question
    {
        public string[] Choices { get; set; }
        public int CorrectChoice { get; set; }

        public ChooseOneQuestion(int id, string header, int marks, QuestionLevel level, string[] choices, int correctChoice)
            : base(id, header, marks, level, "ChooseOne")
        {
            Choices = choices;
            CorrectChoice = correctChoice;
        }

        public override void Display()
        {
            Console.WriteLine($"\n[Choose One] ({Level}) - {Marks} marks");
            Console.WriteLine(Header);
            for (int i = 0; i < Choices.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Choices[i]}");
            }
        }

        public override bool CheckAnswer(string userAnswer)
        {
            if (int.TryParse(userAnswer, out int choice))
            {
                return choice == CorrectChoice;
            }
            return false;
        }
    }

    public class MultipleChoiceQuestion : Question
    {
        public string[] Choices { get; set; }
        public List<int> CorrectAnswers { get; set; }

        public MultipleChoiceQuestion(int id, string header, int marks, QuestionLevel level, string[] choices, List<int> correctAnswers)
            : base(id, header, marks, level, "MultipleChoice")
        {
            Choices = choices;
            CorrectAnswers = correctAnswers;
        }

        public override void Display()
        {
            Console.WriteLine($"\n[Multiple Choice] ({Level}) - {Marks} marks");
            Console.WriteLine(Header);
            Console.WriteLine("(Enter correct choice numbers separated by commas, e.g., 1,3)");
            for (int i = 0; i < Choices.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Choices[i]}");
            }
        }

        public override bool CheckAnswer(string userAnswer)
        {
            try
            {
                List<int> userAnswers = userAnswer.Split(',')
                    .Select(s => int.Parse(s.Trim()))
                    .OrderBy(x => x)
                    .ToList();

                List<int> correct = CorrectAnswers.OrderBy(x => x).ToList();
                return userAnswers.SequenceEqual(correct);
            }
            catch
            {
                return false;
            }
        }
    }

    public class ExamSystem
    {
        private List<Question> questionBank = new List<Question>();
        private int nextId = 1;

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Main Menu:");
                Console.WriteLine("1- Doctor Mode");
                Console.WriteLine("2- Student Mode");
                Console.WriteLine("3- Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DoctorMode();
                        break;
                    case "2":
                        StudentMode();
                        break;
                    case "3":
                        Console.WriteLine("\nThank you for using the Examination System. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("\nInvalid option. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Invalid input. Please enter a number between {min} and {max}.");
            }
        }

        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }
                Console.WriteLine("This field cannot be empty. Please try again.");
            }
        }

        private static List<int> ReadIntList(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                try
                {
                    List<int> values = input.Split(',')
                        .Select(s => int.Parse(s.Trim()))
                        .ToList();

                    if (values.Count > 0 && values.All(v => v >= min && v <= max))
                    {
                        return values;
                    }
                }
                catch
                {
                   
                }
                Console.WriteLine($"Invalid input. Enter numbers between {min} and {max}, separated by commas (e.g. 1,3).");
            }
        }

       
        private static QuestionLevel ReadLevel()
        {
            while (true)
            {
                Console.Write("Enter Question Level (easy/medium/hard): ");
                string input = Console.ReadLine()?.Trim().ToLower();

                if (input == "easy") return QuestionLevel.Easy;
                if (input == "medium") return QuestionLevel.Medium;
                if (input == "hard") return QuestionLevel.Hard;

                Console.WriteLine("Invalid level. Please type easy, medium, or hard.");
            }
        }

        private static bool ReadTrueFalse(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim().ToLower();
                if (input == "true") return true;
                if (input == "false") return false;
                Console.WriteLine("Invalid input. Please type true or false.");
            }
        }

        private static string[] ReadFourChoices()
        {
            string[] choices = new string[4];
            for (int c = 0; c < 4; c++)
            {
                choices[c] = ReadNonEmptyString($"Enter choice {c + 1}: ");
            }
            return choices;
        }

        

        private void DoctorMode()
        {
            Console.Clear();
            int count = ReadInt("How many questions do you want to add? ", 1, 100);

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nAdding Question {i + 1}:");

                int typeChoice = ReadInt("Select Question Type: 1- True/False, 2- Choose One, 3- Multiple Choice\n", 1, 3);
                QuestionLevel level = ReadLevel();

                string header = ReadNonEmptyString("Enter Question Header: ");
                int marks = ReadInt("Enter Question Marks: ", 1, 1000);

                Question question = null;

                switch (typeChoice)
                {
                    case 1:
                        bool tfCorrect = ReadTrueFalse("Enter Correct Answer (true/false): ");
                        question = new TrueFalseQuestion(nextId, header, marks, level, tfCorrect);
                        break;

                    case 2: 
                        string[] choices = ReadFourChoices();
                        int correctChoice = ReadInt("Enter correct choice number (1-4): ", 1, 4);
                        question = new ChooseOneQuestion(nextId, header, marks, level, choices, correctChoice);
                        break;

                    case 3: 
                        string[] mcChoices = ReadFourChoices();
                        List<int> correctAnswers = ReadIntList("Enter correct answers (comma separated, e.g. 1,3): ", 1, 4);
                        question = new MultipleChoiceQuestion(nextId, header, marks, level, mcChoices, correctAnswers);
                        break;
                }

                questionBank.Add(question);
                nextId++;
                Console.WriteLine("Question added successfully!");
            }

            Console.WriteLine($"\nTotal questions in bank: {questionBank.Count}");
            Console.WriteLine("Press any key to return to Main Menu...");
            Console.ReadKey();
        }

       

        private void StudentMode()
        {
            if (questionBank.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("No questions available in the bank.");
                Console.WriteLine("Please ask the Doctor to add questions first.");
                Console.WriteLine("Press any key to return to Main Menu...");
                Console.ReadKey();
                return;
            }

            Console.Clear();

            int examChoice = ReadInt("Choose Exam Type: 1- Practical Exam, 2- Final Exam\n", 1, 2);
            bool isPractical = examChoice == 1;

            QuestionLevel selectedLevel = ReadLevel();

            List<Question> filteredQuestions = questionBank.Where(q => q.Level == selectedLevel).ToList();

            if (filteredQuestions.Count == 0)
            {
                Console.WriteLine($"\nNo questions found for {selectedLevel} level.");
                Console.WriteLine("Press any key to return to Main Menu...");
                Console.ReadKey();
                return;
            }

            int questionsToShow = isPractical
                ? (filteredQuestions.Count + 1) / 2
                : filteredQuestions.Count;

            Random random = new Random();
            List<Question> examQuestions = filteredQuestions
                .OrderBy(q => random.Next())
                .Take(questionsToShow)
                .ToList();

            Console.WriteLine($"\n--- Exam Started ---");

            int totalMarks = 0;
            int obtainedMarks = 0;

            foreach (Question q in examQuestions)
            {
                q.Display();
                Console.Write("Your Answer: ");
                string answer = Console.ReadLine();

                totalMarks += q.Marks;
                if (q.CheckAnswer(answer))
                {
                    obtainedMarks += q.Marks;
                }
            }

            Console.WriteLine($"\nYour Result: {obtainedMarks} / {totalMarks}");
            double percentage = totalMarks > 0 ? (obtainedMarks * 100.0 / totalMarks) : 0;
            Console.WriteLine($"Percentage: {percentage:F2}%");

            if (percentage >= 90) Console.WriteLine("Grade: A+ (Excellent!)");
            else if (percentage >= 80) Console.WriteLine("Grade: A (Very Good)");
            else if (percentage >= 70) Console.WriteLine("Grade: B (Good)");
            else if (percentage >= 60) Console.WriteLine("Grade: C (Pass)");
            else Console.WriteLine("Grade: F (Fail)");

            Console.WriteLine("\nPress any key to return to Main Menu...");
            Console.ReadKey();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            ExamSystem system = new ExamSystem();
            system.Run();
        }
    }
}
