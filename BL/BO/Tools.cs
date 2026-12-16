using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Collections;

namespace BO
{
    internal  static class Tools
    {
       public  static string ToStringProperty<T>(this T item)
        {

            string result = "";
            foreach (PropertyInfo prop in typeof(T).GetProperties())
            {
                object? value = prop.GetValue(item);

                if (value is IEnumerable enumerable && value is not string)
                {
                    result += $"{prop.Name}:\n";
                    foreach (object? element in enumerable)
                    {
                        result += $"   {element}\n";
                    }
                }
                else
                {
                    result += $"{prop.Name}: {value}\n";
                }
            }
            return result;
        }
        private DO.Exam ConvertToDO(BO.Exam item)
        {
            return new DO.Exam
            {
                ExamId = item.ExamId,
                SubjectExam = item.SubjectExam,
                ExamDate = item.ExamDate,
                QuestionCount = item.QuestionCount
            };
        }

        private  DO.Exam ToDO(this BO.Exam item) => new DO.Exam
        {
            ExamId = item.ExamId,
            SubjectExam = (DO.SubjectType)item.SubjectExam,
            ExamDate = item.ExamDate,
            QuestionCount = item.QuestionCount
        };
        private BO.Exam ConvertToBO(DO.Exam item)
        {
            return new BO.Exam
            {
                ExamId = item.ExamId,
                SubjectExam = item.SubjectExam,
                ExamDate = item.ExamDate,
                QuestionCount = item.QuestionCount
            };
        }
        private BO.Student ConvertToBO(DO.Student item)
        {
            return new BO.Student
            {StudentId=item.StudentId,
                Code=item.Code,
                StudentName=item.StudentName,
                ExamId=item.ExamId,
                StudentMark=item.StudentMark,
                QuestionsList=new List<StudentQuestion>(item.QuestionsList)

            };
        }
        private DO.Student ConvertToDO(BO.Student item)
        {
            return new DO.Student
            {
                StudentId = item.StudentId,
                Code = item.Code,
                StudentName = item.StudentName,
                ExamId = item.ExamId,
                StudentMark = item.StudentMark,
                QuestionsList = new List<StudentQuestion>(item.QuestionsList)

            };
        }
    }
}

