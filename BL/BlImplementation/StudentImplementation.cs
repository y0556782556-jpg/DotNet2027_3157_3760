using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlImplementation
{
    internal class StudentImplementation : IStudent
    {
        private DalApi.IDal _dal = DalApi.Factory.Get;

        public int Create(BO.Student item)
        {
            return _dal.Student.Create(item.ConvertToDO());
        }

        public Student? Read(int id, int examId)
        {
            int code = _dal.Student.GetCode(id, examId);
            DO.Student? student = _dal.Student.Read(code);
            return student == null ? null : student.ConvertToBO();
        }
        public List<Student?> ReadAll(Func<Student, bool>? filter = null)
        {
            List<DO.Student?> students = _dal.Student.ReadAll();
            var result = students.Select(student => student.ConvertToBO());
            if (filter != null)
            {
                result = result.Where(filter);
            }
            return result.ToList();

        }

        public void Update(Student item)
        {
            int code = _dal.Student.GetCode(item.StudentId, item.ExamId);
            item.StudentCode = code;
            _dal.Student.Update(item.ConvertToDO());
        }
        public void Delete(int id, int examId)
        {
            int code = _dal.Student.GetCode(id, examId);
            _dal.Student.Delete(code);

        }
        public Student? Read(Func<Student, bool> filter)
        {
            return ReadAll(filter).FirstOrDefault();
        }

        public list<Exam> GetTestsForStudent(int id)
        {
            return _dal.Student.ReadAll(s => s.StudentId == id)
                .Where(s => s!.StudentMark < 70)
                .Select(s => _dal.Exam.Read(s!.ExamId))
                .Where(e => e != null && e.ExamDate.Date >= DateTime.Today)
                .Select(e => e!.ConvertToBO())
                .ToList();
        }
        public List<Question> StartTest(Student student)
        {// Check if the student has already taken the test
            DO.Test test = _dal.Test.Read(student.TestId) ?? throw new BO.BlDoesNotExistException($"מבחן {student.TestId} לא נמצא");
            //create a pool of questions that belong to the subject of the test
            List<DO.Question> pool = _dal.Question.ReadAll(q => q.SubjectId == test.SubjectId).ToList();
            // Check if there are enough questions in the pool for the test
            if (pool.Count < test.NumberOfQuestions)
            {
                throw new BO.BlException($"אין מספיק שאלות במאגר עבור נושא {test.SubjectId}");
            }
            //create a list of questions for the test by randomly selecting questions from the pool
            List<BO.Question> result = new();
            // create a HashSet to keep track of the indexes of the questions that have already been selected
            HashSet<int> usedIndexes = new();
            // randomly select questions from the pool until we have the required number of questions for the test
            for (int i = 0; i < test.QuestionCount; i++)
            {
                int index;
                do
                {
                    index = Random.Shared.Next(pool.Count);
                } while (usedIndexes.Contains(index));
                usedIndexes.Add(index);
                DO.Question question = pool[index];
                List<BO.Answer> answers = _dal.Answer.ReadAll(a => a.QuestionId == question.Id).Select(a => a.ConvertToBO()).ToList();
                result.Add(question.ConvertToBO(answers));


            }
            return result;






        }
        public void CheckTest(BO.Student student)
        {
            DO.Exam exam = _dal.Exam.Read(student.ExamId)
                ?? throw new BlException($"מבחן {student.ExamId} לא נמצא");
            if (exam.QuestionCount == 0)
                throw new BlInvalidDataException("אין שאלות במבחן");

            int correctCount = 0;
            foreach (BO.StudentQuestion sq in student.QuestionsList)
            {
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

                DO.Question question = _dal.Question.Read(sq.QuestionId)
                    ?? throw new BlException($"שאלה {sq.QuestionId} לא נמצאה");
                if (sq.SelectedAnswerId == question.CorrectAnswerId)
                    correctCount++;
            }

            int mark = (int)Math.Round(100.0 * correctCount / exam.QuestionCount);

            DO.Student doStudent = _dal.Student.Read(
                    s => s.StudentId == student.StudentId && s.ExamId == student.ExamId)
                ?? throw new BlException("התלמיד לא נמצא");
            _dal.Student.Update(doStudent with { StudentMark = mark });
        }
    }
}
