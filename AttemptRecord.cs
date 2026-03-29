using System;
using System.Collections.Generic;

namespace QuizzApp
{
    public class AttemptRecord
    {
        public string Username { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public int Correct { get; set; }
        public int Total { get; set; }
        public List<AnswerResult> Results { get; set; } = new();
    }
}
