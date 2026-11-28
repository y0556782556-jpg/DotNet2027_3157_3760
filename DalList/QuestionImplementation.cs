using Dal;
using DalApi;
using DO;
using System.Reflection;
using System.Runtime.InteropServices;
using Tools;
using System.Linq;

namespace DalList
{
    internal class QuestionImplementation : IQuestion
    {
        public int Create(Question item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start creating question");

            int id=DataSource.Config.QuestionId;
            Question question = item with { QuestionId = id };
            DataSource.Questions.Add(question);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            $"Question created successfully with ID: {id}");


            return id;

        }

        public void Delete(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start deleting Question");
            Question question = DataSource.Questions
                .FirstOrDefault(a => a != null && a.QuestionId == id);
            if (question==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                $"Error,id:{id} not found");
                throw new NotExistsExceptions("The id not found");
            }
            DataSource.Questions.Remove(question);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Question deleted successfully");
        }

        public Question? Read(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start reading Question");

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
             MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Finished reading Question");

            return DataSource.Questions.FirstOrDefault(
            x => x != null && x.QuestionId == id);
        }


        public List<Question?> ReadAll(Func<Question, bool>? filter = null)
        public Question? Read(Func<Question, bool> filter)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                "Start reading Question with filter");

            Question? result = DataSource.Questions.FirstOrDefault(x => x != null && filter(x));

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                "Finished reading Question with filter");

            return result;
        }

        public List<Question?> ReadAll()
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start reading all Questions");

            List<Question> result = filter == null
                  ? DataSource.Questions.ToList()
                  : DataSource.Questions.Where(filter).ToList();

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
             MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Finished reading all Questions");

            return result;
        }

        public void Update(Question item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start updating Question");

            Question question = DataSource.Questions
                .FirstOrDefault(a => a != null && a.QuestionId == item.QuestionId);

            if(question==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                $"Error,id:{item.QuestionId} not found");
                throw new Exception($"Question with ID {item.QuestionId} does not exist");
            }
                    DataSource.Questions.Remove(question);
                    DataSource.Questions.Add(item);
                    LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                    MethodBase.GetCurrentMethod().DeclaringType.FullName,
                    "Question updated successfully");
        }
    }
}