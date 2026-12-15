using System;
using System.Collections.Generic;
using System.Text;

namespace BO
{
    public class Exam
    {
        public int ExamId { get; set; }
        public SubjectType SubjectExam { get; set; }
        public DateTime ExamDate { get; set; }
        public int QuestionCount { get; set; }
        public override string ToString() => this.ToStringProperty();

    }
}
