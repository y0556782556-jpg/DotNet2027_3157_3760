


namespace DalTest
{
    using DO;
    using DalApi;
    using System;
    using System.Collections.Generic;

    public static class Initialization
    {
        private static IDal s_dal;

        private static Dictionary<SubjectType, int> examsId = new()
        {
            { SubjectType.Math, 1 },
            { SubjectType.English, 2 },
            { SubjectType.Hebrew, 3 },
            { SubjectType.Biology, 4 },
            { SubjectType.History, 5 }
        };

        private static List<int> questionsId = new()
        {
            1, 2, 3, 4, 5
        };

        private static List<int> answersId = new()
        {
            1, 2, 3, 4, 5, 6, 7, 8, 9, 10
        };

        private static List<int> studentsId = new()
        {
            123, 456, 789, 101, 753,
            963, 785, 155, 893, 745
        };

        private static void CreateExam()
        {
            s_dal.Exam.Create(new Exam(1, SubjectType.Math, DateTime.Now.AddDays(7), 2));
            s_dal.Exam.Create(new Exam(2, SubjectType.English, DateTime.Now.AddDays(5), 2));
            s_dal.Exam.Create(new Exam(3, SubjectType.Hebrew, DateTime.Now.AddDays(10), 2));
            s_dal.Exam.Create(new Exam(4, SubjectType.Biology, DateTime.Now.AddDays(9), 2));
            s_dal.Exam.Create(new Exam(5, SubjectType.History, DateTime.Now.AddDays(8), 2));
        }

        private static void CreateStudents()
        {
            s_dal.Student.Create(new Student(123,1000, "Rachel Levi", 1, 100));
            s_dal.Student.Create(new Student(456, 1001, "Michal Choen", 1, 80));
            s_dal.Student.Create(new Student(789, 1002, "Yeal Israeli", 2, 90));
            s_dal.Student.Create(new Student(101, 1003, "Chaya Rath", 2, 55));
            s_dal.Student.Create(new Student(753, 1004, "Shira Gantz", 3, 78));
            s_dal.Student.Create(new Student(963, 1005, "Ruth Beri", 3, 96));
            s_dal.Student.Create(new Student(785,1006, "Shani More", 4, 100));
            s_dal.Student.Create(new Student(155, 1007, "Renana Vinter", 4, 90));
            s_dal.Student.Create(new Student(893, 1008, "Mali Lev", 5, 89));
            s_dal.Student.Create(new Student(745, 1009, "Naama Sompo", 5, 76));
        }

        private static void CreateQuestion()
        {
            s_dal.Question.Create(new Question(1, SubjectType.Math, "Question0", 1));
            s_dal.Question.Create(new Question(2, SubjectType.English, "Question1", 3));
            s_dal.Question.Create(new Question(3, SubjectType.Hebrew, "Question2", 5));
            s_dal.Question.Create(new Question(4, SubjectType.History, "Question3", 7));
            s_dal.Question.Create(new Question(5, SubjectType.Biology, "Question4", 9));
        }

        private static void CreateAnswer()
        {
            s_dal.Answer.Create(new Answer(1, 1, "answerCorrect0"));
            s_dal.Answer.Create(new Answer(1, 1, "answerUnCorrect0"));
            s_dal.Answer.Create(new Answer(2, 2, "answerCorrect1"));
            s_dal.Answer.Create(new Answer(2, 2, "answerUnCorrect1"));
            s_dal.Answer.Create(new Answer(4, 3, "answerCorrect2"));
            s_dal.Answer.Create(new Answer(4, 3, "answerUnCorrect2"));
            s_dal.Answer.Create(new Answer(1, 4, "answerCorrect3"));
            s_dal.Answer.Create(new Answer(1, 4, "answerUnCorrect3"));
            s_dal.Answer.Create(new Answer(1, 5, "answerCorrect4"));
            s_dal.Answer.Create(new Answer(1, 5, "answerUnCorrect4"));
        }

        private static void CreateStudentQuestion()
        {
            s_dal.StudentQuestion.Create(new StudentQuestion(1, 123, 1, 1, 1));
            s_dal.StudentQuestion.Create(new StudentQuestion(2, 456, 1, 1, 2));
            s_dal.StudentQuestion.Create(new StudentQuestion(3, 789, 2, 2, 3));
            s_dal.StudentQuestion.Create(new StudentQuestion(4, 101, 2, 2, 4));
            s_dal.StudentQuestion.Create(new StudentQuestion(5, 753, 3, 3, 5));
            s_dal.StudentQuestion.Create(new StudentQuestion(6, 963, 3, 3, 6));
            s_dal.StudentQuestion.Create(new StudentQuestion(7, 785, 4, 5, 7));
            s_dal.StudentQuestion.Create(new StudentQuestion(8, 155, 4, 5, 8));
            s_dal.StudentQuestion.Create(new StudentQuestion(9, 893, 5, 4, 9));
            s_dal.StudentQuestion.Create(new StudentQuestion(10, 745, 5, 4, 10));
        }

        public static void Initialize()
        {
            s_dal = DalApi.Factory.Get; 

            CreateExam();
            CreateAnswer();
            CreateQuestion();
            CreateStudents();
            CreateStudentQuestion();
        }
    }
}