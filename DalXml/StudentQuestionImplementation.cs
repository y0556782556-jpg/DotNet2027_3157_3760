namespace Dal;
using DalApi;
using DO;
using System.Reflection;
using System.Xml.Serialization;

internal class StudentQuestionImplementation : IStudentQuestion
{
    private const string path = @"..\xml\studentquestions.xml";
    XmlSerializer serializer = new(typeof(List<StudentQuestion>));
    private List<StudentQuestion> Load()
    {
        using (StreamReader reader = new(path))
            return (List<StudentQuestion>)serializer.Deserialize(reader)!;
    }

    private void Save(List<StudentQuestion> studentQuestion)
    {
        using (StreamWriter writer = new(path))
            serializer.Serialize(writer, studentQuestion);
    }
    public int Create(StudentQuestion item)
    {
        List<StudentQuestion> list = Load();
        int id = Config.StudentQuestionId;
        StudentQuestion studentQuestion = item with { StudentQuestionId = id };
        list.Add(studentQuestion);
        Save(list);


        return id;
    }

    public void Delete(int id)
    {
        throw new DalDeletionImpossibleException("StudentQuestions cannot be deleted from the system");
    }

    public StudentQuestion? Read(int id)
    {
        List<StudentQuestion> list = Load();
        StudentQuestion? result = list.FirstOrDefault(x => x != null && x.StudentQuestionId == id);
        return result;
    }
    public StudentQuestion? Read(Func<StudentQuestion, bool> filter)
    {
        List<StudentQuestion> list = Load();
        StudentQuestion? result = list.FirstOrDefault(x => x != null && filter(x));
        return result;
    }

    public List<StudentQuestion?> ReadAll(Func<StudentQuestion, bool>? filter = null)
    {
        List<StudentQuestion> list = Load();
        List<StudentQuestion> result = filter == null
                 ? list
                 : list.Where(filter).ToList();

        return result;
    }

    public void Update(StudentQuestion item)
    {
        List<StudentQuestion> list = Load();
        StudentQuestion studentQuestion = list
            .FirstOrDefault(a => a != null && a.StudentQuestionId == item.StudentQuestionId);
        if (studentQuestion == null)
        {
            throw new DalNotExistsExceptions($"StudentQuestion with ID {item.StudentQuestionId} does not exist");
        }
        list.Remove(studentQuestion);
        list.Add(item);
        Save(list);
    }
}
