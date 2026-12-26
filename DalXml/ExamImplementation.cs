 // המחלקה Config נמצאת ב-namespace DalXml
namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml.Serialization;
using Tools;

// מימוש הגישה למבחנים בעזרת XmlSerializer
internal class ExamImplementation : IExam
{
    private static readonly string FilePath = @"..\xml\exams.xml";
    private static readonly XmlSerializer s_serializer = new XmlSerializer(typeof(List<Exam>));
    private static List<Exam> Load()
    {
        using (FileStream fs = new FileStream(FilePath, FileMode.Open))
        {
            List<Exam>? exams = s_serializer.Deserialize(fs) as List<Exam>;
            return exams ?? new List<Exam>();
        }
    }
    private static void Save(List<Exam> exams)
    {
        using (FileStream fs = new FileStream(FilePath, FileMode.Create))
        {
            s_serializer.Serialize(fs, exams);
        }
    }


    public int Create(Exam item)
    {
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
        MethodBase.GetCurrentMethod().Name,
        "Start creating exam");

        List<Exam> exams = Load();
        int id = Config.ExamId;
        exams.Add(item with { ExamId = id });
        Save(exams);
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
      $"Exam created successfully with ID: {id}");
        return id;

    }


    public void Delete(int id)
    {
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Error, exams cannot be deleted");
        throw new DalDeletionImpossibleException("Exams cannot be deleted from the system");
    }


    public Exam? Read(int id)
    {
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                "Start reading Exam");
        List<Exam> exams = Load();
        Exam? result = exams.FirstOrDefault(x => x != null && x.ExamId == id);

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
        List<Exam> exams = Load();
        Exam? result = exams.FirstOrDefault(filter);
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
        List<Exam> exams = Load();
        List<Exam?> result = filter == null ? exams.Cast<Exam?>().ToList() : exams.Where(filter).Cast<Exam?>().ToList();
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
        List<Exam> exams = Load();
        Exam? exam = exams.FirstOrDefault(e => e.ExamId == item.ExamId);
        if (exam == null)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
                MethodBase.GetCurrentMethod().Name,
                $"Error, Exam with ID {item.ExamId} not found");
            throw new DalNotExistsExceptions($"Exam with ID {item.ExamId} does not exist");
        }
        exams.Remove(exam);
        exams.Add(item);
        Save(exams);
        LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName,
            MethodBase.GetCurrentMethod().Name,
            "Exam updated successfully");
    }
}

