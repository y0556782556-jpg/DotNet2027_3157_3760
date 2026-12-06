using System;
using System.Collections.Generic;
using System.Text;

namespace BlApi
{
    public interface IBl
    {
        IStudent Student { get; }
        IExam Exam { get; }
        IQuestion Question { get; }
    }
}
