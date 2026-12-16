using Dal;
using DalApi;
using DO;
using System.Reflection;
using Tools;
using System.Linq;

namespace Dal
{
    internal class StudentImplementation : IStudent
    {
        public int Create(Student item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start creating student");

            int code = GetCode(item.StudentId, item.ExamId);

            if (DataSource.Students.Any(s => s?.Code == code))
            {  
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                $"Error,student with ID {item.StudentId} already exists");
                throw new DalExistsIdExceptions($"Student with ID {item.StudentId} already exists");
            }
            DataSource.Students.Add(item with { Code = code });
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            $"Student created successfully with ID: {item.StudentId}");
            return code;
           
        }

        public void Delete(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start deleting Student");

            Student student = DataSource.Students
                .FirstOrDefault(a => a != null && a.Code == id);
            if(student==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                $"Error,id:{id} not found");
                throw new DalNotExistsExceptions("Student with ID {id} does not exist");
            }
            DataSource.Students.Remove(student);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Student deleted successfully");
        }

        public Student? Read(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start reading Student");

            Student? result = DataSource.Students.FirstOrDefault(x => x != null && x.Code == id);

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Finished reading Student");
            return result;
        }

        public Student? Read(Func<Student, bool> filter)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start reading Student with filter");

            Student? result = DataSource.Students.FirstOrDefault(x => x != null && filter(x));

            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Finished reading Student with filter");

            return result;
        }


        public List<Student?> ReadAll(Func<Student, bool>? filter = null)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start reading all Students");

            List<Student> result = filter == null
                 ? DataSource.Students.ToList()
                : DataSource.Students.Where(s => s != null && filter(s)).ToList();
            
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
             MethodBase.GetCurrentMethod().Name,
            "Finished reading all Students");

            return result;
        }

        public void Update(Student item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start updating Student");

            Student student = DataSource.Students
                            .FirstOrDefault(a => a != null && a.Code == item.Code);
            if(student==null)
            {
                LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                $"Error,id:{item.StudentId} not found");

                throw new DalNotExistsExceptions($"Student with ID {item.StudentId} does not exist");
            }
                    DataSource.Students.Remove(student);
                    DataSource.Students.Add(item);
                    LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                    MethodBase.GetCurrentMethod().Name,
                    "Student updated successfully");
        }
       public int GetCode(int studentId, int examId)
        {
            return int.Parse($"{studentId}{examId}");

        }

    }
}
