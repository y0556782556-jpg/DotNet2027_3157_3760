using System;
using System.Collections.Generic;
using System.Text;
using BO;

namespace BlApi
{
    internal interface IStudent
    {
        int Create(Student item); //Creates new entity object in DAL
        Student? Read(int id); //Reads entity object by its ID 
        List<Student?> ReadAll(Func<Student, bool>? filter = null);// stage 2
        void Update(Student item); //Updates entity object
        void Delete(int id); //Deletes an object by its Id
        Student? Read(Func<Student, bool> filter);

        list<Exam> GetTestsForStudent(int id);
        List<Question> StartTest(Student student);
        void CheckTest(Student student);
    }
}
