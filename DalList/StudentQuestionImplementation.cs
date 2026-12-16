using Dal;
using DalApi;
using DO;
using System.Reflection;
using Tools;
using System.Linq;

namespace Dal
{
    internal class StudentQuestionImplementation : IStudentQuestion
    {
        public int Create(StudentQuestion item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start creating studentQuestion");


            int id=DataSource.Config.StudentQuestionId;
            StudentQuestion studentQuestion = item with { StudentQuestionId = id };
            DataSource.StudentQuestions.Add(studentQuestion);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            $"StudentQuestion created successfully with ID: {id}");

            return id;
        }

        public void Delete(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            $"Error,not to delete");
            throw new DalDeletionImpossibleException("StudentQuestions cannot be deleted from the system");
        }

        public StudentQuestion? Read(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start reading StudentQuestion");

            StudentQuestion? result = DataSource.StudentQuestions.FirstOrDefault(x => x != null && x.StudentQuestionId == id);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Finished reading StudentQuestion");
            return result;
        }
        public StudentQuestion? Read(Func<StudentQuestion, bool> filter)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start reading StudentQuestion with filter");

            StudentQuestion? result = DataSource.StudentQuestions.FirstOrDefault(x => x != null && filter(x));

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Finished reading StudentQuestion with filter");

            return result;
        }

        public List<StudentQuestion?> ReadAll(Func<StudentQuestion, bool>? filter = null)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start reading all StudentQuestions");

            List<StudentQuestion> result = filter == null
                     ? DataSource.StudentQuestions.ToList()
                     : DataSource.StudentQuestions.Where(filter).ToList();

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
             MethodBase.GetCurrentMethod().Name,
            "Finished reading all StudentQuestions");

            return result;
        }

        public void Update(StudentQuestion item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start updating StudentQuestion");

            StudentQuestion studentQuestion = DataSource.StudentQuestions
                .FirstOrDefault(a => a != null && a.StudentQuestionId == item.StudentQuestionId);
            if(studentQuestion==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                $"Error,id:{item.StudentQuestionId} not found");

                throw new DalNotExistsExceptions($"StudentQuestion with ID {item.StudentQuestionId} does not exist");
            }
                    DataSource.StudentQuestions.Remove(studentQuestion);
                    DataSource.StudentQuestions.Add(item);
                    LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                    MethodBase.GetCurrentMethod().Name,
                    "StudentQuestion updated successfully");
        }
    }
}