using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{

    public class SecretQuestion : BaseModel
    {
        public long UserId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public string AnswerSalt { get; set; }
        public string QuestionReference { get; set; }
    }
}
