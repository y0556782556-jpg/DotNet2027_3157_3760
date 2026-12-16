using Dal;
using DalApi;
using DO;

using System.Reflection;
using Tools;
using System.Linq;

namespace Dal
{
    internal class AnswerImplementation : IAnswer
    {
        public int Create(Answer item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start creating answer");

            int id = DataSource.Config.AnswerId;
            Answer answer = item with { AnswerId = id };
            DataSource.Answers.Add(answer);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
                   $"Answer created successfully with ID: {id}");
            return id;

        }

        public void Delete(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
             MethodBase.GetCurrentMethod().Name,
            "Start deleting Answer");

            Answer? answer = DataSource.Answers
                .FirstOrDefault(a => a.AnswerId == id);
            if (answer==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                $"Error,id:{id} not found");
                
                throw new DalNotExistsExceptions($"Answer with ID {id} does not exist");

            }
            DataSource.Answers.Remove(answer);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Answer deleted successfully");

        }

        public Answer? Read(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start reading Answer");

            Answer? result = DataSource.Answers.FirstOrDefault(x => x != null && x.AnswerId == id);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Finished reading Answer");
            return result;
        }
        public Answer? Read(Func<Answer, bool> filter)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start reading Answer with filter");

            Answer? result = DataSource.Answers.FirstOrDefault(x => x != null && filter(x));

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Finished reading Answer with filter");

            return result;
        }

        public List<Answer> ReadAll(Func<Answer, bool>? filter = null)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start reading all Answers");

            List<Answer> result = filter == null
                ? DataSource.Answers.ToList()
                : DataSource.Answers.Where(filter).ToList();


            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
             MethodBase.GetCurrentMethod().Name,
            "Finished reading all Answers");

            return result;
        }

        public void Update(Answer item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start updating Answer");

            Answer? answer = DataSource.Answers
                .FirstOrDefault(a => a != null && a.AnswerId == item.AnswerId);
            if(answer==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                $"Error,id:{item.AnswerId} not found");

                throw new DalNotExistsExceptions($"Answer with ID {item.AnswerId} does not exist");

            }
            DataSource.Answers.Remove(answer);
             DataSource.Answers.Add(item);

             LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
             MethodBase.GetCurrentMethod().Name,
             "Answer updated successfully");
        }
    }
}
