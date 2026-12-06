using BO;
using System;
using System.Collections.Generic;
using System.Text;
using BO;

namespace BlApi
{
    internal interface IExam
    {
        int Create(Exam item); //Creates new entity object in DAL
        Exam? Read(int id); //Reads entity object by its ID 
        List<Exam?> ReadAll(Func<Exam, bool>? filter = null);// stage 2
        void Update(Exam item); //Updates entity object
        void Delete(int id); //Deletes an object by its Id
        Exam? Read(Func<Exam, bool> filter);
    }
}
