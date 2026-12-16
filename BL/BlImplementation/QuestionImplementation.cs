using BlApi;
using System;
using System.Collections.Generic;
using System.Text;
using static BO.Tools;

namespace BlImplementation
{
    internal class QuestionImplementation : IQuestion
    {
        private readonly DalApi.IDal _dal = DalApi.Factory.Get;
        public int Create(BO.Question item)
        {
            if (item.AnswersList == null || item.AnswersList.Count(a => a.CorrectAnswer) != 1)
                throw new BO.BlInvalidDataException("Exactly one answer must be correct");
            DO.Question q = item.ConvertToDO();
            int questionId = _dal.Question.Create(q);
            int correctAnswerId = 0;
            foreach (BO.Answer a in item.AnswersList)
            {
                DO.Answer ans = a.ConvertToDO();
                ans = ans with { QuestionId = questionId };
                int newAnswerId = _dal.Answer.Create(ans);
                if (a.CorrectAnswer)
                    correctAnswerId = newAnswerId;
            }
            q = q with { QuestionId = questionId, CorrectAnswerId = correctAnswerId };
            _dal.Question.Update(q);
            return questionId;
        }
        private BO.Question WithAnswers(DO.Question q)
        {
            BO.Question result = q.ConvertToBO();
            result.AnswersList = (from a in _dal.Answer.ReadAll()
                                  where a.QuestionId == q.QuestionId
                                  select new BO.Answer
                                  {
                                      AnswerId = a.AnswerId,
                                      AnswerContent = a.AnswerContent,
                                      CorrectAnswer = a.AnswerId == q.CorrectAnswerId
                                  }).ToList();
            return result;
        }
        public BO.Question? Read(int id)
        {
            DO.Question? q = _dal.Question.Read(id);
            return q == null ? null : WithAnswers(q);
        }
        public List<BO.Question?> ReadAll(Func<BO.Question, bool>? filter = null)
        {
            List<DO.Question?> questions = _dal.Question.ReadAll();

            var result = from question in questions select WithAnswers(question);
            if (filter != null)
            {
                result = result.Where(filter);
            }
            return result.ToList();
        }
        public void Update(BO.Question item)
        {
            if (item.AnswersList == null || item.AnswersList.Count(a => a.CorrectAnswer) != 1)
                throw new BO.BlInvalidDataException("Exactly one answer must be correct");
            try
            {
                _dal.Question.Update(item.ConvertToDO());
                // 1. מחיקת תשובות שהוסרו מהשאלה
                _dal.Answer.ReadAll(a => a.QuestionId == item.QuestionId)
                    .Where(old => !item.AnswersList.Any(a => a.AnswerId == old.AnswerId))
                    .ToList()
                    .ForEach(old => _dal.Answer.Delete(old.AnswerId));

                // 2. שמירת כל התשובות שנשארו או נוספו
                int correctAnswerId = 0;
                foreach (BO.Answer a in item.AnswersList)
                {
                    
                    DO.Answer ans = a.ConvertToDO() with { QuestionId = item.QuestionId };
                    int answerId = a.AnswerId;
                    if (answerId == 0)
                        answerId = _dal.Answer.Create(ans);
                    else
                        _dal.Answer.Update(ans);
                    if (a.CorrectAnswer)
                        correctAnswerId = answerId;
                }

                // 3. שמירת מזהה התשובה הנכונה
                _dal.Question.Update(item.ConvertToDO() with { CorrectAnswerId = correctAnswerId });
            }
            catch(DO.DalNotExistsExceptions ex)
            {
                throw new BO.BlNotExistsExceptions($"Question with ID {item.QuestionId} does not exist",ex);
            }
        }
        public void Delete(int id)
        {
            try
            {
                _dal.Question.Delete(id);
                _dal.Answer.ReadAll(a => a.QuestionId == id)
                      .ForEach(a => _dal.Answer.Delete(a.AnswerId));
            }
            catch (DO.DalNotExistsExceptions ex)
            {
                throw new BO.BlNotExistsExceptions($"Question with ID {id} does not exist", ex);
            }
        }
        public BO.Question? Read(Func<BO.Question, bool> filter)
        {
            return ReadAll(filter).FirstOrDefault();
        }
    }
}

