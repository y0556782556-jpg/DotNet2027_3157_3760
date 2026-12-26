namespace Dal;
using DalApi;

// מימוש IDal בעזרת קבצי XML, כ-Singleton
internal sealed class DalXml : IDal
{
    private static readonly DalXml instance = new DalXml();
    public static DalXml Instance { get { return instance; } }

    private DalXml() { }

    public IStudent Student { get; } = new StudentImplementation();
    public IAnswer Answer { get; } = new AnswerImplementation();
    public IExam Exam { get; } = new ExamImplementation();
    public IQuestion Question { get; } = new QuestionImplementation();
    public IStudentQuestion StudentQuestion { get; } = new StudentQuestionImplementation();
}
