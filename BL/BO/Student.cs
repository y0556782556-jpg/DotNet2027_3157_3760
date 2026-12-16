using System;
using System.Collections.Generic;
using System.Text;

namespace BO
{
    public class Student
    {
        public int StudentId { get; set; }
        public int Code { get; set; }
        public string StudentName { get; set; }
        public int ExamId { get; set; }
        public int StudentMark { get; set; }
        public List<StudentQuestion> QuestionsList { get; set; }

        public override string ToString() => this.ToStringProperty();
    }
}
