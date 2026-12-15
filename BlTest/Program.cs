namespace BlTest
{
    internal class Program
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        private static void PrintMainMenu()
        {
            Console.WriteLine("Hi,Select the desired object");
            Console.WriteLine("To take a test, press 1,\r\nTo exit, press 0");
        }

        private static int GetIntInput(string str)
        {
            int result;
            Console.WriteLine(str);
            string selection;
            selection = Console.ReadLine() ?? "";
            while (!int.TryParse(selection, out result))
            {
                Console.WriteLine("Invalid input\r\nPlease try again");
                selection = Console.ReadLine() ?? "";
            }
            return result;
        }
    
        private static void TakeTest()
        {
            int id = GetIntInput("Insert ID: ");
            List<BO.Exam> list = s_bl.Student.GetTestsForStudent(id);
            if (list.Count == 0)
            {
                Console.WriteLine("You don't have any exams to take.");
                return;
            }
            foreach(BO.Exam e in list)
                Console.WriteLine(e);
            int examId = GetIntInput("Insert Exam: ");
            if (!list.Any(e => e.ExamId == examId))
            {
                Console.WriteLine("This exam is not in your list");
                return;
            }
            BO.Student? student = s_bl.Student.Read(s => s.StudentId == id && s.ExamId == examId);
            if (student == null)
            {
                Console.WriteLine("Student not found");
                return;
            }
            List<BO.Question> questions = s_bl.Student.StartTest(student);

            student.QuestionsList = new List<BO.StudentQuestion>();
            foreach (BO.Question q in questions)
            {
                Console.WriteLine(q.QuestionContent);
                Console.WriteLine("The answers: ");
                foreach(BO.Answer a in q.AnswersList)
                {
                    Console.WriteLine($"{a.AnswerId} - {a.AnswerContent}");
                }
                int ans = GetIntInput("Insert answer: ");
                student.QuestionsList.Add(new BO.StudentQuestion
                {
                    QuestionId = q.QuestionId,
                    SelectedAnswerId = ans
                });

            }
            s_bl.Student.CheckTest(student);
            BO.Student? updated = s_bl.Student.Read(s => s.StudentId == id && s.ExamId == examId);
            Console.WriteLine($"Your grade: {updated?.StudentMark}");
        }
        static void Main(string[] args)
        {
            DalTest.Initialization.Initialize();



            string selection = "start";
            while (selection != "0")
            {
                PrintMainMenu();
                selection = Console.ReadLine();
                try
                {
                    switch (selection)
                    {
                        case "1":
                            TakeTest();
                            break;
                        case "0":
                            break;
                        default:
                            Console.WriteLine("Wrong input, please enter again");
                            break;

                    }
                }
                catch(Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
