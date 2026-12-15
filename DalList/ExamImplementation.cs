using Dal;
using DalApi;
using DO;
using System.Reflection;
using Tools;
using System.Linq;

namespace DalList
{
    internal class ExamImplementation : IExam
    {
        public int Create(Exam item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
           "Start creating exam");

            int id = DataSource.Config.ExamId;
            Exam newExam = item with { ExamId = id };
            DataSource.Exams.Add(newExam);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
             MethodBase.GetCurrentMethod().DeclaringType.FullName,
            $"Exan created successfully with ID: {id}");
            return id;



        }

        public void Delete(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            $"Error,not to delete");
            throw new DeletionImpossibleException("Exams cannot be deleted from the system");
        }

        public Exam? Read(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start reading Exam");

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
             MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Finished reading Exam");
            return DataSource.Exams.FirstOrDefault(
            x => x != null && x.ExamId == id);

        }

        public Exam? Read(Func<Exam, bool> filter)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                "Start reading Exam with filter");
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
             MethodBase.GetCurrentMethod().DeclaringType.FullName,
             "Finished reading Exam with filter");
            return DataSource.Exams.FirstOrDefault(x => x != null && filter(x));
        }

        public List<Exam?> ReadAll(Func<Exam, bool>? filter = null)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start reading all Exams");

            List<Exam> result = filter == null
                ? DataSource.Exams.ToList()
                : DataSource.Exams.Where(filter).ToList();

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Finished reading all Exams");

            return result;
        }

        public void Update(Exam item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Start updating Exam");
            Exam? exam = DataSource.Exams
              .FirstOrDefault(a => a != null && a.ExamId == item.ExamId);
            if (exam == null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
                MethodBase.GetCurrentMethod().DeclaringType.FullName,
                $"Error,id:{item.ExamId} not found");
                throw new NotExistsExceptions($"Exam with ID {item.ExamId} does not exist");
            }
            DataSource.Exams.Remove(exam);
            DataSource.Exams.Add(item);
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().Name,
            MethodBase.GetCurrentMethod().DeclaringType.FullName,
            "Exam updated successfully");



        }
    }
}