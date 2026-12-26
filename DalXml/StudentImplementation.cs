namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml.Linq;
using Tools;
internal class StudentImplementation : IStudent
{

    private static XElement LoadXml() => XElement.Load(FilePath);

    private static void SaveXml(XElement root) => root.Save(FilePath);

    private static XElement ToXml(Student s) =>
        new XElement(STUDENT,
            new XElement(ID, s.StudentId),
            new XElement(NAME, s.StudentName),
            new XElement(MARK, s.StudentMark),
            new XElement(EXAM_ID, s.ExamId),
        new XElement(CODE, s.Code)
            );

    private static Student FromXml(XElement e) =>
     new Student(
         int.Parse(e.Element(ID)!.Value),
         int.Parse(e.Element(CODE)!.Value),
         e.Element(NAME)!.Value,
         int.Parse(e.Element(EXAM_ID)!.Value),
         int.Parse(e.Element(MARK)!.Value));


    const string FilePath = @"..\xml\students.xml";
    const string STUDENT = "Student";
    const string NAME = "StudentName";
    const string ID = "StudentId";
    const string EXAM_ID = "ExamId";
    const string MARK = "StudentMark";
    const string CODE = "Code";



    public int Create(Student item)
    {
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
        MethodBase.GetCurrentMethod().Name,
        "Start creating student");

        int code = GetCode(item.StudentId, item.ExamId);
        XElement root = LoadXml();
        if (root.Elements(STUDENT).Any(e => e.Element(CODE)!.Value == code.ToString()))
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            $"Error,student with ID {item.StudentId} already exists");
            throw new DalExistsIdExceptions($"Student with ID {item.StudentId} already exists");
        }

        root.Add(ToXml(item with { Code = code }));
        SaveXml(root);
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
        XElement root = LoadXml();
        XElement? student = root.Elements(STUDENT)
                   .FirstOrDefault(e => e.Element(CODE)!.Value == id.ToString());
        if (student == null)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            $"Error,id:{id} not found");
            throw new DalNotExistsExceptions($"Student with ID {id} does not exist");
        }
        student.Remove();
        SaveXml(root);
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
        MethodBase.GetCurrentMethod().Name,
        "Student deleted successfully");
    }

    public Student? Read(int id)
    {
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Start reading Student");


        Student? result = Read(s => s.Code == id);
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Finished reading Student");
        return result;
    }

    public Student? Read(Func<Student, bool> filter)
    {
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            " reading Student with filter");
        return LoadXml().Elements(STUDENT)
                   .Select(e => FromXml(e))
                   .FirstOrDefault(filter);
     

    }


    public List<Student?> ReadAll(Func<Student, bool>? filter = null)
    {
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
        MethodBase.GetCurrentMethod().Name,
        "Start reading all Students");

        IEnumerable<Student> students = LoadXml().Elements(STUDENT)
                 .Select(e => FromXml(e));
        if (filter != null)
            students = students.Where(filter);


        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
         MethodBase.GetCurrentMethod().Name,
        "Finished reading all Students");

        return students.ToList<Student?>();
    }

    public void Update(Student item)
    {
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
        MethodBase.GetCurrentMethod().Name,
        "Start updating Student");
        XElement root = LoadXml();
      XElement? student= root.Elements(STUDENT).FirstOrDefault( e => e.Element(CODE)!.Value == item.Code.ToString());


        if (student == null)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            $"Error,id:{item.StudentId} not found");

            throw new DalNotExistsExceptions($"Student with ID {item.StudentId} does not exist");
        }
       student.Remove();
        root.Add(ToXml(item));
        SaveXml(root);
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
        MethodBase.GetCurrentMethod().Name,
        "Student updated successfully");
    }
    public int GetCode(int studentId, int examId)
    {
        return int.Parse($"{studentId}{examId}");

    }

}
