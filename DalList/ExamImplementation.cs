using Dal;
using DalApi;
using DO;
using System.Reflection;
using Tools;
using System.Linq;

namespace Dal
{
    internal class ExamImplementation : IExam
    {
        public int Create(Exam item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
           "Start creating exam");

            int id = DataSource.Config.ExamId;
            Exam newExam = item with { ExamId = id };
            DataSource.Exams.Add(newExam);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
             MethodBase.GetCurrentMethod().Name,
            $"Exan created successfully with ID: {id}");
            return id;



        }

        public void Delete(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            $"Error,not to delete");
            throw new DalDeletionImpossibleException("Exams cannot be deleted from the system");
        }

       
        public Exam? Read(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start reading Exam");

            Exam? result = DataSource.Exams.FirstOrDefault(x => x != null && x.ExamId == id);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Finished reading Exam");
            return result;
        }

        public Exam? Read(Func<Exam, bool> filter)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start reading Exam with filter");

            Exam? result = DataSource.Exams.FirstOrDefault(x => x != null && filter(x));

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Finished reading Exam with filter");
            return result;
        }
        

        public List<Exam?> ReadAll(Func<Exam, bool>? filter = null)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start reading all Exams");

            List<Exam> result = filter == null
                ? DataSource.Exams.ToList()
                : DataSource.Exams.Where(filter).ToList();

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Finished reading all Exams");

            return result;
        }

        public void Update(Exam item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start updating Exam");
            Exam? exam = DataSource.Exams
              .FirstOrDefault(a => a != null && a.ExamId == item.ExamId);
            if (exam == null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                $"Error,id:{item.ExamId} not found");
                throw new DalNotExistsExceptions($"Exam with ID {item.ExamId} does not exist");
            }
            DataSource.Exams.Remove(exam);
            DataSource.Exams.Add(item);
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Exam updated successfully");



        }
    }
}