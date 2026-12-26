namespace Dal;
using DalApi;
using DO;
using System.Reflection;
using System.Xml.Serialization;

internal class QuestionImplementation : IQuestion
{
    private const string path = @"..\xml\questions.xml";
    XmlSerializer serializer = new(typeof(List<Question>));
    private List<Question> Load()
    {
        using (StreamReader reader = new(path))
            return (List<Question>)serializer.Deserialize(reader)!;
    }

    private void Save(List<Question> questions)
    {
        using (StreamWriter writer = new(path))
            serializer.Serialize(writer, questions);
    }
    public int Create(Question item)
    {
        List<Question> list = Load();
        int id = Config.QuestionId;
        Question question = item with { QuestionId = id };
        list.Add(question);
        Save(list);

        return id;

    }

    public void Delete(int id)
    {
        List<Question> list = Load();
        Question question = list
            .FirstOrDefault(a => a != null && a.QuestionId == id);
        if (question == null)
        {
            throw new DalNotExistsExceptions($"Question with ID {id} does not exist");
        }
        list.Remove(question);
       Save(list);
    }

    public Question? Read(int id)
    {
        List<Question> list = Load();
        Question? result = list.FirstOrDefault(x => x != null && x.QuestionId == id);
        return result;
    }



    public Question? Read(Func<Question, bool> filter)
    {
        List<Question> list = Load();
        Question? result = list.FirstOrDefault(x => x != null && filter(x));

        return result;
    }

    public List<Question?> ReadAll(Func<Question, bool>? filter = null)
    {
        List<Question> list = Load();
        List<Question> result = filter == null
              ? list
              : list.Where(filter).ToList();
        return result;
    }

    public void Update(Question item)
    {
        List<Question> list = Load();
        Question question = list
            .FirstOrDefault(a => a != null && a.QuestionId == item.QuestionId);

        if (question == null)
        {
            throw new DalNotExistsExceptions($"Question with ID {item.QuestionId} does not exist");
        }
        list.Remove(question);
        list.Add(item);
        Save(list);
    }
}
