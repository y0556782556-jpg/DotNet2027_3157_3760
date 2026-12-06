using BlApi;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlImplementation
{
    internal class Bl:IBl
    {
        public IStudent Student => new StudentImplementation();
        public IExam exam => new ExamImplementation();
        public IQuestion question => new QuestionImplementation();
    }
}
