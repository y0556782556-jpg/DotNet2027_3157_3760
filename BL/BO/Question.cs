using System;
using System.Collections.Generic;
using System.Text;

namespace BO
{
    public class Question
    {
        public int QuestionId { get; set; }
        public SubjectType SubjectType { get; set; }
        public string QuestionContent { get; set; }
        public int CorrectAnswerId { get; set; }
        public List<Answer> AnswersList { get; set; }
        public override string ToString() => this.ToStringProperty();
    }
}
