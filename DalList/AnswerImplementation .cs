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
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                "Start creating answer");

            int id = DataSource.Config.AnswerId;
            Answer answer = item with { AnswerId = id };
            DataSource.Answers.Add(answer);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
                   $"Answer created successfully with ID: {id}");
            return id;

        }

        public void Delete(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
             MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start deleting Answer");

            Answer? answer = DataSource.Answers
                .FirstOrDefault(a => a.AnswerId == id);
            if (answer==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                $"Error,id:{id} not found");
                
                throw new NotExistsExceptions($"Answer with ID {id} does not exist");

            }
            DataSource.Answers.Remove(answer);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Answer deleted successfully");

        }

        public Answer? Read(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
           MethodBase.GetCurrentMethod().DeclaringType.FullName,
           "Start reading Answer");

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
             MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Finished reading Answer");
            return DataSource.Answers.FirstOrDefault(
                 x => x != null && x.AnswerId == id);
        }
        public Answer? Read(Func<Answer, bool> filter)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                "Start reading Answer with filter");

            Answer? result = DataSource.Answers.FirstOrDefault(x => x != null && filter(x));

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                "Finished reading Answer with filter");

            return result;
        }

        public List<Answer> ReadAll(Func<Answer, bool>? filter = null)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start reading all Answers");

            List<Answer> result = filter == null
                ? DataSource.Answers.ToList()
                : DataSource.Answers.Where(filter).ToList();


            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
             MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Finished reading all Answers");

            return result;
        }

        public void Update(Answer item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start updating Answer");

            Answer? answer = DataSource.Answers
                .FirstOrDefault(a => a != null && a.AnswerId == item.AnswerId);
            if(answer==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                $"Error,id:{item.AnswerId} not found");

                throw new NotExistsExceptions($"Answer with ID {item.AnswerId} does not exist");

            }
            DataSource.Answers.Remove(answer);
             DataSource.Answers.Add(item);

             LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
             MethodBase.GetCurrentMethod().DeclaringType.FullName,
             "Answer updated successfully");
        }
    }
}
