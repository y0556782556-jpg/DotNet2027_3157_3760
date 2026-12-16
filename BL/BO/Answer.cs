using System;
using System.Collections.Generic;
using System.Text;

namespace BO
{
    public class Answer
    {
        public int AnswerId { get; set; }
        public string AnswerContent { get; set; }
        public bool CorrectAnswer { get; set; }
        public override string ToString() => this.ToStringProperty(); 
    }
}
