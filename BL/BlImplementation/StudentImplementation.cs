using BlApi;
using System;
using System.Collections.Generic;
using System.Text;
using static BO.Tools;

namespace BlImplementation
{
    internal class StudentImplementation : IStudent
    {
        private DalApi.IDal _dal = DalApi.Factory.Get;

        public int Create(BO.Student item)
        {
            try
            {
                return _dal.Student.Create(item.ConvertToDO());
            }
            catch (DO.DalExistsIdExceptions ex)
            {
                throw new BO.BlExistsIdExceptions($"Student with ID {item.StudentId} already exists", ex);
            }
        }
        public BO.Student? Read(int id, int examId)
        {
            int code = _dal.Student.GetCode(id, examId);
            DO.Student? student = _dal.Student.Read(code);
            return student == null ? null : student.ConvertToBO();
        }
        public List<BO.Student?> ReadAll(Func<BO.Student, bool>? filter = null)
        {
            List<DO.Student?> students = _dal.Student.ReadAll();
            var result = students.Select(student => student.ConvertToBO());
            if (filter != null)
            {
                result = result.Where(filter);
            }
            return result.ToList();

        }

        public void Update(BO.Student item)
        {
            try
            {
                item.Code = _dal.Student.GetCode(item.StudentId, item.ExamId);
                _dal.Student.Update(item.ConvertToDO());
            }
            catch (DO.DalNotExistsExceptions ex)
            {
                throw new BO.BlNotExistsExceptions($"Student with ID {item.StudentId} does not exist", ex);
            }
        }
        public void Delete(int id, int examId)
        {
            try
            {
                int code = _dal.Student.GetCode(id, examId);
                _dal.Student.Delete(code);
            }
            catch (DO.DalNotExistsExceptions ex)
            {
                throw new BO.BlNotExistsExceptions($"Student with ID {id} does not exist", ex);
            }
        }
        public BO.Student? Read(Func<BO.Student, bool> filter)
        {
            return ReadAll(filter).FirstOrDefault();
        }

        public List<BO.Exam> GetTestsForStudent(int id)
        {
            return _dal.Student.ReadAll(s => s.StudentId == id)
                .Where(s => s!.StudentMark < 70)
                .Select(s => _dal.Exam.Read(s!.ExamId))
                .Where(e => e != null && e.ExamDate.Date >= DateTime.Today)
                .Select(e => e!.ConvertToBO())
                .ToList();
        }
        public List<BO.Question> StartTest(BO.Student student)
        {
            // שליפת פרטי המבחן
            DO.Exam? exam = _dal.Exam.Read(student.ExamId);
            if (exam == null)
                throw new BO.BlNotExistsExceptions($"מבחן {student.ExamId} לא נמצא");

            // מאגר השאלות בנושא המבחן
            List<DO.Question?> pool = _dal.Question.ReadAll(q => q.SubjectType == exam.SubjectExam);
            if (pool.Count < exam.QuestionCount)
                throw new BO.BlInvalidDataException($"אין מספיק שאלות במאגר עבור נושא {exam.SubjectExam}");

            List<BO.Question> result = new();
            HashSet<int> usedIndexes = new(); // שאלות שכבר הוגרלו
            for (int i = 0; i < exam.QuestionCount; i++)
            {
                int index;
                do
                {
                    index = Random.Shared.Next(pool.Count);
                } while (usedIndexes.Contains(index));
                usedIndexes.Add(index);

                DO.Question question = pool[index]!;
                BO.Question boQuestion = question.ConvertToBO();
                boQuestion.AnswersList = _dal.Answer.ReadAll(a => a.QuestionId == question.QuestionId)
                    .Select(a => a!.ConvertToBO(question.CorrectAnswerId)).ToList();
                result.Add(boQuestion);
            }
            return result;
        }                                                   
        public void CheckTest(BO.Student student)
        {
            // שליפת פרטי המבחן
            DO.Exam? exam = _dal.Exam.Read(student.ExamId);
            if (exam == null)
                throw new BO.BlNotExistsExceptions($"מבחן {student.ExamId} לא נמצא");
            if (exam.QuestionCount == 0)
                throw new BO.BlInvalidDataException("אין שאלות במבחן");

            int correctCount = 0;
            foreach (BO.StudentQuestion sq in student.QuestionsList)
            {
                // המרה ל-DO, השלמת השדות החסרים ע"י with ושמירה
                DO.StudentQuestion doSq = new DO.StudentQuestion
                {
                    QuestionId = sq.QuestionId,
                    SelectedAnswerId = sq.SelectedAnswerId
                };
                _dal.StudentQuestion.Create(doSq with
                {
                    StudentId = student.StudentId,
                    ExamId = student.ExamId
                });

                // בדיקה האם התשובה שנבחרה היא הנכונה
                DO.Question? question = _dal.Question.Read(sq.QuestionId);
                if (question == null)
                    throw new BO.BlNotExistsExceptions($"שאלה {sq.QuestionId} לא נמצאה");
                if (sq.SelectedAnswerId == question.CorrectAnswerId)
                    correctCount++;
            }

            // חישוב הציון ועדכון התלמיד
            int mark = (int)Math.Round(100.0 * correctCount / exam.QuestionCount);
            DO.Student? doStudent = _dal.Student.Read(
                s => s.StudentId == student.StudentId && s.ExamId == student.ExamId);
            if (doStudent == null)
                throw new BO.BlNotExistsExceptions("התלמיד לא נמצא");
            _dal.Student.Update(doStudent with { StudentMark = mark });
        }
    }
}
