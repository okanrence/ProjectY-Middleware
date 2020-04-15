using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{

    public class SecretQuestion
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public string AnswerSalt { get; set; }
        public DateTime DateCreated { get; set; }
        public string QuestionReference { get; set; }
    }
}
