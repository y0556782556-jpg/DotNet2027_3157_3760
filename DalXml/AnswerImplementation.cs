namespace Dal;
using DalApi;
using DO;
using System.Xml.Serialization;

internal class AnswerImplementation : IAnswer
{
    private const string path = @"..\xml\answers.xml";
    XmlSerializer serializer = new(typeof(List<Answer>));
    private List<Answer> Load()
    {
        using (StreamReader reader = new(path))
            return (List<Answer>)serializer.Deserialize(reader)!;
    }

    private void Save(List<Answer> answers)
    {
        using (StreamWriter writer = new(path))
            serializer.Serialize(writer, answers);
    }
    public int Create(Answer item)
    {
        int id = Config.AnswerId;
        
        Answer answer = item with { AnswerId = id };
        List<Answer> list = Load();
        list.Add(answer);
        Save(list);
        return id;

    }

    public void Delete(int id)
    {
        List<Answer> list = Load();
        Answer? answer = list
            .FirstOrDefault(a => a.AnswerId == id);
        if (answer == null)
        {
            throw new DalNotExistsExceptions($"Answer with ID {id} does not exist");
        }
        list.Remove(answer);
        Save(list);
    }

    public Answer? Read(int id)
    {
        List<Answer> list = Load();
        Answer? result = list.FirstOrDefault(x => x != null && x.AnswerId == id);
        return result;
    }
    public Answer? Read(Func<Answer, bool> filter)
    {
        List<Answer> list = Load();
        Answer? result = list.FirstOrDefault(x => x != null && filter(x));
        return result;
    }

    public List<Answer?> ReadAll(Func<Answer, bool>? filter = null)
    {
        List<Answer> list = Load();
        List<Answer> result = filter == null
            ? list
            : list.Where(filter).ToList();
        return result;
    }

    public void Update(Answer item)
    {
        List<Answer> list = Load();
        Answer? answer = list
            .FirstOrDefault(a => a != null && a.AnswerId == item.AnswerId);
        if (answer == null)
        {
            throw new DalNotExistsExceptions($"Answer with ID {item.AnswerId} does not exist");
        }
        list.Remove(answer);
        list.Add(item);
        Save(list);
    }
}