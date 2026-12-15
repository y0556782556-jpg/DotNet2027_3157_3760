using BlApi;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlImplementation
{
    internal class StudentImplementation : IStudent
    {
        private DalApi.IDal _dal = DalApi.Factory.Get;



        public int Create(BO.Student item) //Creates new entity object in DAL
        {
            throw new NotImplementedException();
        }

        public BO.Student? Read(int id) //Reads entity object by its ID
        {
            throw new NotImplementedException();
        }

        public List<BO.Student?> ReadAll(Func<BO.Student, bool>? filter = null) // stage 2
        {
            throw new NotImplementedException();
        }

        public void Update(BO.Student item) //Updates entity object
        {
            throw new NotImplementedException();
        }

        public void Delete(int id) //Deletes an object by its Id
        {
            throw new NotImplementedException();
        }

        public BO.Student? Read(Func<BO.Student, bool> filter)
        {
            throw new NotImplementedException();
        }

        public List<BO.Exam> GetTestsForStudent(int id)
        {
            throw new NotImplementedException();
        }

        public List<BO.Question> StartTest(BO.Student student)
        {
            throw new NotImplementedException();
        }

        public void CheckTest(BO.Student student)
        {
            throw new NotImplementedException();
        }
    }
}
