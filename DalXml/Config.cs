using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DalXml
{
    internal static class Config
    {
        private static readonly string s_data_config = "data-config";
        // הנתיב לקובץ הקונפיגורציה
        private static readonly string s_path = @$"..\xml\{s_data_config}.xml";

        internal static int ExamId => GetNext("ExamId");
        internal static int QuestionId => GetNext("QuestionId");
        internal static int AnswerId => GetNext("AnswerId");
        internal static int StudentQuestionId => GetNext("StudentQuestionId");

        private static int GetNext(string name)
        {
            XElement root = XElement.Load(s_path);
            XElement element = root.Element(name)!;
            int current = (int)element;
            element.SetValue(current + 1);
            root.Save(s_path);
            return current;
        }


    }
}
