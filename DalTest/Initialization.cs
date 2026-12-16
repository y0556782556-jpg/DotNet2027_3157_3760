namespace DalTest;

using DO;
using DalApi;

/// <summary>
/// אתחול בסיס הנתונים: 5 מבחנים, 20 שאלות, 60 תשובות ו-25 נבחנים (5 לכל מבחן)
/// </summary>
public static class Initialization
{
    private static IDal s_dal = null!;

    private const int questionsInExam = 3;

    // המזהים נוצרים ב-DAL, ולכן שומרים את הערכים שחזרו מ-Create
    private static readonly List<int> examsId = new();
    private static readonly List<int> questionsId = new();

    private static readonly SubjectType[] subjects =
    {
        SubjectType.Math, SubjectType.English, SubjectType.Hebrew, SubjectType.Biology, SubjectType.History
    };

    // נושא, תוכן השאלה, מיקום התשובה הנכונה (מתחיל ב-0), תשובות
    private static readonly (SubjectType Subject, string Content, int Correct, string[] Answers)[] questionsData =
    {
        (SubjectType.Math, "7 * 8 = ?", 1, new[] { "54", "56", "64" }),
        (SubjectType.Math, "What is 25% of 80?", 0, new[] { "20", "25", "40" }),
        (SubjectType.Math, "Solve: 2x + 6 = 14", 2, new[] { "3", "5", "4" }),
        (SubjectType.Math, "How many degrees are in a triangle?", 1, new[] { "90", "180", "360" }),

        (SubjectType.English, "What is the past tense of 'go'?", 2, new[] { "goed", "gone", "went" }),
        (SubjectType.English, "What is the plural of 'child'?", 0, new[] { "children", "childs", "childes" }),
        (SubjectType.English, "She ___ to school every day.", 1, new[] { "go", "goes", "going" }),
        (SubjectType.English, "What is the opposite of 'early'?", 0, new[] { "late", "fast", "soon" }),

        (SubjectType.Hebrew, "How many letters are in the Hebrew alphabet (without final letters)?", 1, new[] { "20", "22", "27" }),
        (SubjectType.Hebrew, "How many final letters are there in Hebrew?", 2, new[] { "3", "4", "5" }),
        (SubjectType.Hebrew, "What is the plural of 'sefer'?", 0, new[] { "sfarim", "sfarot", "sefers" }),
        (SubjectType.Hebrew, "Which letter comes after 'gimel'?", 1, new[] { "bet", "dalet", "he" }),

        (SubjectType.Biology, "Which organ pumps the blood?", 0, new[] { "Heart", "Liver", "Lungs" }),
        (SubjectType.Biology, "Which gas do plants absorb in photosynthesis?", 2, new[] { "Oxygen", "Nitrogen", "Carbon dioxide" }),
        (SubjectType.Biology, "What is the basic unit of life?", 1, new[] { "Atom", "Cell", "Tissue" }),
        (SubjectType.Biology, "How many legs does an insect have?", 0, new[] { "6", "8", "4" }),

        (SubjectType.History, "Who built the First Temple?", 1, new[] { "King David", "King Solomon", "Ezra" }),
        (SubjectType.History, "Which empire destroyed the Second Temple?", 2, new[] { "Babylon", "Greece", "Rome" }),
        (SubjectType.History, "In which year was the State of Israel founded?", 0, new[] { "1948", "1917", "1967" }),
        (SubjectType.History, "Which empire was defeated by the Hasmoneans?", 1, new[] { "Persian", "Seleucid", "Roman" })
    };

    // תעודת זהות, שם, מספר תשובות נכונות (null = עוד לא ניגשה למבחן). 5 נבחנים לכל מבחן, לפי הסדר
    private static readonly (int Id, string Name, int? CorrectCount)[] studentsData =
    {
        (123, "Rachel Levi", 3), (456, "Michal Cohen", 2), (111, "Sara Klein", null), (112, "Lea Katz", 1), (113, "Dina Roth", 3),
        (789, "Yael Israeli", 3), (101, "Chaya Rath", 1), (114, "Miri Stern", null), (115, "Tova Adler", 3), (116, "Rivka Weiss", 2),
        (753, "Shira Gantz", 2), (963, "Ruth Beri", 3), (117, "Esti Gold", null), (118, "Noa Segal", 1), (119, "Bracha Fried", 3),
        (785, "Shani More", 3), (155, "Renana Vinter", 3), (120, "Hadas Blau", null), (121, "Ayala Perl", 2), (122, "Malka Green", 1),
        (893, "Mali Lev", 3), (745, "Naama Sompo", 2), (124, "Yehudit Paz", null), (125, "Efrat Shor", 1), (126, "Gila Berg", 3)
    };

    private static void createExams()
    {
        for (int i = 0; i < subjects.Length; i++)
            examsId.Add(s_dal.Exam.Create(new Exam(0, subjects[i], DateTime.Now.AddDays(5 + i), questionsInExam)));
    }

    private static void createQuestions()
    {
        // מזהה התשובה הנכונה מתעדכן ב-createAnswers, אחרי שהתשובות נוצרו
        foreach (var q in questionsData)
            questionsId.Add(s_dal.Question.Create(new Question(0, q.Subject, q.Content, 0)));
    }

    private static void createAnswers()
    {
        for (int i = 0; i < questionsData.Length; i++)
        {
            var q = questionsData[i];
            int[] answersId = q.Answers
                .Select(content => s_dal.Answer.Create(new Answer(0, questionsId[i], content)))
                .ToArray();
            s_dal.Question.Update(new Question(questionsId[i], q.Subject, q.Content, answersId[q.Correct]));
        }
    }

    private static void createStudents()
    {
        for (int i = 0; i < studentsData.Length; i++)
        {
            var s = studentsData[i];
            int mark = (int)Math.Round(100.0 * (s.CorrectCount ?? 0) / questionsInExam);
            // הקוד (השדה השני) מחושב ב-DAL
            s_dal.Student.Create(new Student(s.Id, 0, s.Name, examsId[i / 5], mark));
        }
    }

    private static void createStudentQuestions()
    {
        for (int i = 0; i < studentsData.Length; i++)
        {
            var s = studentsData[i];
            if (s.CorrectCount == null)
                continue;

            SubjectType subject = subjects[i / 5];
            List<Question?> questions = s_dal.Question.ReadAll(q => q.SubjectType == subject)
                .Take(questionsInExam).ToList();
            for (int j = 0; j < questions.Count; j++)
            {
                Question question = questions[j]!;
                int selectedAnswerId = j < s.CorrectCount
                    ? question.CorrectAnswerId
                    : s_dal.Answer.Read(a => a.QuestionId == question.QuestionId
                                          && a.AnswerId != question.CorrectAnswerId)!.AnswerId;
                s_dal.StudentQuestion.Create(
                    new StudentQuestion(0, s.Id, examsId[i / 5], question.QuestionId, selectedAnswerId));
            }
        }
    }

    /// <summary>
    /// מאתחלת את כל הרשימות
    /// </summary>
    public static void Initialize()
    {
        s_dal = DalApi.Factory.Get;

        createExams();
        createQuestions();
        createAnswers();
        createStudents();
        createStudentQuestions();
    }
}
