using System;
using System.Collections.Generic;
using System.Text;
using BO;

namespace BlApi
{
    public interface IQuestion
    {
        int Create(BO.Question item); //Creates new entity object in DAL
        Question? Read(int id); //Reads entity object by its ID 
        List<Question?> ReadAll(Func<Question, bool>? filter = null);// stage 2
        void Update(Question item); //Updates entity object
        void Delete(int id); //Deletes an object by its Id
        Question? Read(Func<Question, bool> filter);
    }
}
