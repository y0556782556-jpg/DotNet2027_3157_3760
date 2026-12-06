using BlApi;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlImplementation
{
    internal class ExamImplementation:IExam
    {
        private DalApi.IDal _dal = DalApi.Factory.Get;
    }
}
