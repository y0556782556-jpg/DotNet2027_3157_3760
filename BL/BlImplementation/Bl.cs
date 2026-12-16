using BlApi;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlImplementation
{
    internal class Bl:IBl
    {
        public IStudent Student => new StudentImplementation();
        public IExam Exam => new ExamImplementation();
        public IQuestion Question => new QuestionImplementation();
    }
}
