using BlApi;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlImplementation
{
    internal class QuestionImplementation:IQuestion
    {
        private DalApi.IDal _dal = DalApi.Factory.Get;

        public DO.Question ConvertToDO(BO.Question item)
        {
            return new DO.Question {
                QuestionId = item.QuestionId,
                SubjectType = item.SubjectType,
                QuestionContent = item.QuestionContent,
                CorrectAnswerId = item.CorrectAnswerId
                }; 
        }
        public BO.Question ConvertToBO(DO.Question item)
        {
            return new BO.Question
            {
                QuestionId = item.QuestionId,
                SubjectType = item.SubjectType,
                QuestionContent = item.QuestionContent,
                CorrectAnswerId = item.CorrectAnswerId
            };
        }
        public int Create(BO.Question item)
        {
            //if (item.AnswersList.Count(a => a.AnswerId == item.CorrectAnswerId) != 1)
            //    throw new BO.BlInvalidDataException("Exactly one answer must be correct");
            DO.Question q = ConvertToDO(item);
            int questionId = _dal.Question.Create(q);
            int correctAnswerId = 0;
            foreach (BO.Answer a in item.AnswersList)
            {
                DO.Answer ans = ConvertToDO(a);
                ans.QuestionId = questionId;
                int newAnswerId = _dal.Answer.Create(ans);
                if (a.AnswerId == item.CorrectAnswerId)
                    correctAnswerId = newAnswerId;
            }
            q.QuestionId = questionId;
            q.CorrectAnswerId = correctAnswerId;
            _dal.Question.Update(q);
            return questionId;
        }
        public BO.Question? Read(int id)
        {
            DO.Question? q = _dal.Question.Read(id);
            return q == null ? null : ConvertToBO(q);
        }
        public List<Question?> ReadAll(Func<Question, bool>? filter = null)
        {
            List<DO.Question?> questions = _dal.question.ReadAll();
            var result = questions.Select(question => ConvertToBO(question));
            if (filter != null)
            {
                result = result.Where(filter);
            }
            return result.ToList();
        }
       public void Update(BO.Question item)
        {
             _dal.Question.Update(ConvertToDO(item));
        }
        public void Delete(int id)
        {
            _dal.Question.Delete(id);
        }
       public Question? Read(Func<Question, bool> filter)
        {
            return ReadAll(filter).FirstOrDefault();
        }
    }
}
