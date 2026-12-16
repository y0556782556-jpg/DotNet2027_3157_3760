using Dal;
using DalApi;
using DO;
using System.Reflection;
using System.Runtime.InteropServices;
using Tools;
using System.Linq;

namespace Dal
{
    internal class QuestionImplementation : IQuestion
    {
        public int Create(Question item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start creating question");

            int id=DataSource.Config.QuestionId;
            Question question = item with { QuestionId = id };
            DataSource.Questions.Add(question);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            $"Question created successfully with ID: {id}");


            return id;

        }

        public void Delete(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start deleting Question");
            Question question = DataSource.Questions
                .FirstOrDefault(a => a != null && a.QuestionId == id);
            if (question==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                $"Error,id:{id} not found");
                throw new DalNotExistsExceptions($"Question with ID {id} does not exist");
            }
            DataSource.Questions.Remove(question);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Question deleted successfully");
        }

        public Question? Read(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start reading Question");

            Question? result = DataSource.Questions.FirstOrDefault(x => x != null && x.QuestionId == id);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Finished reading Question");
            return result;
        }



        public Question? Read(Func<Question, bool> filter)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start reading Question with filter");

            Question? result = DataSource.Questions.FirstOrDefault(x => x != null && filter(x));

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Finished reading Question with filter");

            return result;
        }

        public List<Question?> ReadAll(Func<Question, bool>? filter = null)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start reading all Questions");

            List<Question> result = filter == null
                  ? DataSource.Questions.ToList()
                  : DataSource.Questions.Where(filter).ToList();

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
             MethodBase.GetCurrentMethod().Name,
            "Finished reading all Questions");

            return result;
        }

        public void Update(Question item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start updating Question");

            Question question = DataSource.Questions
                .FirstOrDefault(a => a != null && a.QuestionId == item.QuestionId);

            if(question==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                $"Error,id:{item.QuestionId} not found");
                throw new DalNotExistsExceptions($"Question with ID {item.QuestionId} does not exist");
            }
                    DataSource.Questions.Remove(question);
                    DataSource.Questions.Add(item);
                    LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                    MethodBase.GetCurrentMethod().Name,
                    "Question updated successfully");
        }
    }
}