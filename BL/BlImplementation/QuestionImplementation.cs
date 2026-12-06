using BlApi;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlImplementation
{
    internal class QuestionImplementation:IQuestion
    {
        private DalApi.IDal _dal = DalApi.Factory.Get;
    }
}
