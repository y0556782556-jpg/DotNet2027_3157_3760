using System;
using System.Collections.Generic;
using System.Text;

namespace BO
{
    public class StudentQuestion
    {
        public int QuestionId { get; set; }
        public int SelectedAnswerId { get; set; }
        public override string ToString() => this.ToStringProperty();
    }
}
