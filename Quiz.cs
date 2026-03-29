using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizzApp
{
    public class Quiz
    {
        public string Topic { get; set; }
        public string Level { get; set; }
        public List<Question> Questions { get; set; }
        public Quiz(string topic, string level, List<Question> questions)
        {
            Topic = topic;
            Level = level;
            Questions = questions;
        }
    }
}
