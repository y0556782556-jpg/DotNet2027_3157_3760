using BlApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static BO.Tools;
namespace BlImplementation
{
    internal class ExamImplementation :IExam
    {
        private readonly DalApi.IDal _dal = DalApi.Factory.Get;


            public int Create(BO.Exam item)
        {
            if (item.QuestionCount <= 0)
                throw new BO.BlInvalidDataException("Question count must be positive");
            return _dal.Exam.Create(item.ConvertToDO());
        }
        public BO.Exam? Read(int id)
        {
            DO.Exam? exam = _dal.Exam.Read(id);

            return exam == null ? null : exam.ConvertToBO();
        }
        public List<BO.Exam?> ReadAll(Func<BO.Exam, bool>? filter = null)
        {
            List<DO.Exam?> exams = _dal.Exam.ReadAll();
            var result = exams.Select(exam => exam.ConvertToBO());
            if (filter != null)
            {
                result = result.Where(filter);
            }
            return result.ToList();
        }
        public void Update(BO.Exam item)
        {
            if (item.QuestionCount <= 0)
                throw new BO.BlInvalidDataException("Question count must be positive");
            try
              {
                   _dal.Exam.Update(item.ConvertToDO());
              }
               catch (DO.DalNotExistsExceptions ex)
              {
                  throw new BO.BlNotExistsExceptions($"Exam with ID {item.ExamId} does not exist", ex);
               }
        }
        public void Delete(int id)
        {
            try
            {
                _dal.Exam.Delete(id);
            }
            catch (DO.DalDeletionImpossibleException ex)
            {
                throw new BO.BlDeletionImpossibleException($"Exams cannot be deleted from the system", ex);
            }

        }
        public BO.Exam? Read(Func<BO.Exam, bool> filter)
        {
            return ReadAll(filter).FirstOrDefault();

        }
    }
}


