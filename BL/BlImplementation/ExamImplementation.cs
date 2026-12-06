using BlApi;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace BlImplementation
{
    internal class ExamImplementation : IExam
    {
        private DalApi.IDal _dal = DalApi.Factory.Get;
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
        public int Create(Exam item)
        {
            return _dal.Exam.Create(ConvertToDO(item));
        }
      public  Exam? Read(int id)
        {
            DO.Exam? exam = _dal.Exam.Read(id);

            return exam == null ? null : ConvertToBO(exam);
        }
       public List<Exam?> ReadAll(Func<Exam, bool>? filter = null)
        {
            List<DO.Exam?> exams = _dal.Exam.ReadAll();
            var result = exams.Select(exam => ConvertToBO(exam));
            if (filter != null)
            {
                result = result.Where(filter);
            }
            return result.ToList();
        }
         public void Update(Exam item)
        {
            _dal.Exam.Update(ConvertToDO(item));

        }
       public void Delete(int id)
        {
            _dal.Exam.Delete(id);

        }
      public  Exam? Read(Func<Exam, bool> filter)
        {
            return ReadAll(filter).FirstOrDefault();

        }
    }
}
