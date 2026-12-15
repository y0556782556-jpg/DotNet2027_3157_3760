using Dal;
using DalApi;
using DO;
using System.Reflection;
using Tools;
using System.Linq;

namespace DalList
{
    internal class StudentQuestionImplementation : IStudentQuestion
    {
        public int Create(StudentQuestion item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start creating studentQuestion");


            int id=DataSource.Config.StudentQuestionId;
            StudentQuestion studentQuestion = item with { StudentQuestionId = id };
            DataSource.StudentQuestions.Add(studentQuestion);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            $"StudentQuestion created successfully with ID: {id}");

            return id;
        }

        public void Delete(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            $"Error,not to delete");
            throw new DeletionImpossibleException("StudentQuestions cannot be deleted from the system");
        }

        public StudentQuestion? Read(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start reading StudentQuestion");
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
             MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Finished reading StudentQuestion");

            return DataSource.StudentQuestions.FirstOrDefault(
                       x => x != null && x.StudentQuestionId == id);
        }

        public StudentQuestion? Read(Func<StudentQuestion, bool> filter)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                "Start reading StudentQuestion with filter");

            StudentQuestion? result = DataSource.StudentQuestions.FirstOrDefault(x => x != null && filter(x));

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                "Finished reading StudentQuestion with filter");

            return result;
        }

        public List<StudentQuestion?> ReadAll(Func<StudentQuestion, bool>? filter = null)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start reading all StudentQuestions");

            List<StudentQuestion> result = filter == null
                     ? DataSource.StudentQuestions.ToList()
                     : DataSource.StudentQuestions.Where(filter).ToList();

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
             MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Finished reading all StudentQuestions");

            return result;
        }

        public void Update(StudentQuestion item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start updating StudentQuestion");

            StudentQuestion studentQuestion = DataSource.StudentQuestions
                .FirstOrDefault(a => a != null && a.StudentQuestionId == item.StudentQuestionId);
            if(studentQuestion==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                $"Error,id:{item.StudentQuestionId} not found");

                throw new NotExistsExceptions($"StudentQuestion with ID {item.StudentQuestionId} does not exist");
            }
                    DataSource.StudentQuestions.Remove(studentQuestion);
                    DataSource.StudentQuestions.Add(item);
                    LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                    MethodBase.GetCurrentMethod().DeclaringType.FullName,
                    "StudentQuestion updated successfully");
        }
    }
}