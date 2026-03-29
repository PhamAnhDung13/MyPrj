using System;
using System.Collections.Generic;
using System.Linq;

namespace QuizzApp
{
    // Mô tả 1 câu hỏi
    public class Question
    {
        public string Text { get; set; } = string.Empty;              // Nội dung câu hỏi
        public List<string> Options { get; set; } = new List<string>(); // Danh sách đáp án (nếu có)
        public List<int> CorrectAnswers { get; set; } = new List<int>(); // Index các đáp án đúng
        public string QuestionType { get; set; } = "multiple_choice";    // "multiple_choice", "multiple_select", "fill_blank", "true_false"
    }

    // QuestionBank với lớp subject -> topic -> level -> List<Question>
    public static class QuestionBank
    {
        // AllQuestions[subject][topic][level] = List<Question>
        public static Dictionary<string, Dictionary<string, Dictionary<string, List<Question>>>> AllQuestions { get; private set; }

        static QuestionBank()
        {
            AllQuestions = new Dictionary<string, Dictionary<string, Dictionary<string, List<Question>>>>(StringComparer.OrdinalIgnoreCase);
            InitializeQuestions();
        }

        private static void InitializeQuestions()
        {
            // ---------- MÔN: Toán ("toan") ----------
            var toan = new Dictionary<string, Dictionary<string, List<Question>>>(StringComparer.OrdinalIgnoreCase);

            // =======================================================================================================
            // Chủ đề: Các số trong phạm vi 10, 20, 100
            // =======================================================================================================
            toan["Các số trong phạm vi 10, 20, 100"] = new Dictionary<string, List<Question>>(StringComparer.OrdinalIgnoreCase)
            {
                // Lớp 1
                ["1"] = new List<Question>
                {
                    new Question {
                        Text = "Số nào lớn hơn 7?",
                        Options = new List<string>{ "5","9","3","1" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Điền số còn thiếu: 2, 3, 4, __ , 6",
                        Options = new List<string>{ "5" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn tất cả số chẵn trong dãy: 1,2,3,4,5,6,7,8,9,10",
                        Options = new List<string>{ "2","4","6","8","10" },
                        CorrectAnswers = new List<int>{ 0,1,2,3,4 },
                        QuestionType = "multiple_select"
                    },
                    new Question {
                        Text = "Số 10 nhỏ hơn số 9. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Trong các số sau, số nào là lớn nhất?",
                        Options = new List<string>{ "7","8","9","Tất cả các đáp án trên" },
                        CorrectAnswers = new List<int>{ 2 },
                        QuestionType = "multiple_choice"
                    }
                },

                // Lớp 2 (ví dụ nâng khó nhẹ)
                ["2"] = new List<Question>
                {
                    new Question {
                        Text = "Số nào nằm giữa 14 và 16?",
                        Options = new List<string>{ "13","15","17" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Điền số còn thiếu: 12, 14, __, 18",
                        Options = new List<string>{ "16" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn tất cả các số chẵn: 11,12,13,14",
                        Options = new List<string>{ "11","12","13","14" },
                        CorrectAnswers = new List<int>{ 1,3 },
                        QuestionType = "multiple_select"
                    },
                    new Question {
                        Text = "10 là chẵn. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Số lớn nhất trong: 18, 20, 19, Tất cả các đáp án trên?",
                        Options = new List<string>{ "18","20","19","Tất cả các đáp án trên" },
                        CorrectAnswers = new List<int>{ 1 }, // 20 là lớn nhất (index 1)
                        QuestionType = "multiple_choice"
                    }
                }
            };

            // =======================================================================================================
            // Chủ đề: Phép cộng, trừ (không nhớ, có nhớ)
            // =======================================================================================================
            toan["Phép cộng, trừ (không nhớ, có nhớ)"] = new Dictionary<string, List<Question>>(StringComparer.OrdinalIgnoreCase)
            {
                ["1"] = new List<Question>
                {
                    new Question {
                        Text = "3 + 2 = ?",
                        Options = new List<string>{ "4","5","6" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Điền số: 7 - 4 = __",
                        Options = new List<string>{ "3" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn tất cả phép tính có kết quả bằng 5:",
                        Options = new List<string>{ "2+3","6-1","3+1","5+0" },
                        CorrectAnswers = new List<int>{ 0,1,3 }, // 2+3=5, 6-1=5, 5+0=5
                        QuestionType = "multiple_select"
                    },
                    new Question {
                        Text = "5 - 5 = 0. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Phép tính nào cho kết quả 10?",
                        Options = new List<string>{ "7+2","6+4","8+3","Tất cả các đáp án trên" },
                        CorrectAnswers = new List<int>{ 1 }, // 6+4 = 10
                        QuestionType = "multiple_choice"
                    }
                },

                ["2"] = new List<Question>
                {
                    new Question {
                        Text = "8 + 7 = ?",
                        Options = new List<string>{ "14","15","16" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Điền: 15 - 6 = __",
                        Options = new List<string>{ "9" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn tất cả phép tính có kết quả bằng 10:",
                        Options = new List<string>{ "5+5","10-0","7+2","6+3" },
                        CorrectAnswers = new List<int>{ 0,1 }, // 5+5=10, 10-0=10. 7+2=9, 6+3=9
                        QuestionType = "multiple_select"
                    },
                    new Question {
                        Text = "10 + 0 = 10. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Phép tính nào bằng 12?",
                        Options = new List<string>{ "6+6","7+4","8+5","Tất cả các đáp án trên" },
                        CorrectAnswers = new List<int>{ 0 }, // 6+6=12. Nếu chọn "Tất cả..." thì 7+4 và 8+5 sai.
                        QuestionType = "multiple_choice"
                    }
                }
            };

            // =======================================================================================================
            // Chủ đề: Đo độ dài, đo khối lượng đơn giản
            // =======================================================================================================
            toan["Đo độ dài, đo khối lượng đơn giản"] = new Dictionary<string, List<Question>>(StringComparer.OrdinalIgnoreCase)
            {
                ["1"] = new List<Question>
                {
                    new Question {
                        Text = "Thước thường dùng để đo gì?",
                        Options = new List<string>{ "Độ dài","Khối lượng","Thời gian" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Cân dùng để đo __",
                        Options = new List<string>{ "khối lượng" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn tất cả vật nhẹ hơn 1 kg:",
                        Options = new List<string>{ "Quyển sách","Bút chì","Cục gạch","Cái bàn" },
                        CorrectAnswers = new List<int>{ 0,1 }, // Quyển sách và bút chì
                        QuestionType = "multiple_select"
                    },
                    new Question {
                        Text = "1 m = 100 cm. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Đơn vị đo độ dài là:",
                        Options = new List<string>{ "cm","kg","giờ","Tất cả các đáp án trên" },
                        CorrectAnswers = new List<int>{ 0 }, // cm là đơn vị độ dài
                        QuestionType = "multiple_choice"
                    }
                },

                ["2"] = new List<Question>
                {
                    new Question {
                        Text = "1 kg = ? g",
                        Options = new List<string>{ "100","1000","10" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Điền: 200 cm = __ m",
                        Options = new List<string>{ "2" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn vật có khối lượng nhỏ hơn 1 kg:",
                        Options = new List<string>{ "Laptop","Bút chì","Tủ lạnh","Xe máy" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "1 m dài hơn 100 cm. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 1 }, // Sai
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Đơn vị nào không phải đo khối lượng?",
                        Options = new List<string>{ "kg","g","m","Tất cả các đáp án trên" },
                        CorrectAnswers = new List<int>{ 2 },
                        QuestionType = "multiple_choice"
                    }
                }
            };

            // =======================================================================================================
            // Chủ đề: Hình học: hình vuông, tam giác, tròn, chữ nhật
            // =======================================================================================================
            toan["Hình học: hình vuông, hình tròn, hình tam giác, hình chữ nhật"] = new Dictionary<string, List<Question>>(StringComparer.OrdinalIgnoreCase)
            {
                ["1"] = new List<Question>
                {
                    new Question {
                        Text = "Hình nào có 4 cạnh bằng nhau?",
                        Options = new List<string>{ "Hình vuông","Hình tam giác","Hình tròn" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Hình có 3 cạnh là hình __",
                        Options = new List<string>{ "tam giác" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn tất cả hình có 4 góc vuông:",
                        Options = new List<string>{ "Hình chữ nhật","Hình vuông","Hình tam giác" },
                        CorrectAnswers = new List<int>{ 0,1 },
                        QuestionType = "multiple_select"
                    },
                    new Question {
                        Text = "Hình tròn có cạnh. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Hình nào có thể gọi là tứ giác?",
                        Options = new List<string>{ "Hình vuông","Hình chữ nhật","Hình tam giác","Tất cả các đáp án trên" },
                        CorrectAnswers = new List<int>{ 3 }, // Cả hình vuông và hình chữ nhật đều là tứ giác
                        QuestionType = "multiple_choice"
                    }
                },

                ["2"] = new List<Question>
                {
                    new Question {
                        Text = "Một hình vuông có mấy cạnh?",
                        Options = new List<string>{ "3","4","5" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Điền: Hình có 360 độ là hình __ (tổng các góc trong đa giác).",
                        Options = new List<string>{ "tứ giác" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn tất cả hình có đường tròn:",
                        Options = new List<string>{ "Đĩa","Hình vuông","Bánh xe" },
                        CorrectAnswers = new List<int>{ 0,2 },
                        QuestionType = "multiple_select"
                    },
                    new Question {
                        Text = "Một tam giác có 3 đỉnh. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Hình nào không phải là đa giác?",
                        Options = new List<string>{ "Hình vuông","Hình chữ nhật","Hình tròn","Tất cả các đáp án trên" },
                        CorrectAnswers = new List<int>{ 2 },
                        QuestionType = "multiple_choice"
                    }
                }
            };

            // =======================================================================================================
            // Chủ đề: Làm quen với thời gian (ngày, giờ)
            // =======================================================================================================
            toan["Làm quen với thời gian (ngày, giờ)"] = new Dictionary<string, List<Question>>(StringComparer.OrdinalIgnoreCase)
            {
                ["1"] = new List<Question>
                {
                    new Question {
                        Text = "Một ngày có bao nhiêu giờ?",
                        Options = new List<string>{ "12","24","60" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Điền số: 1 giờ = __ phút",
                        Options = new List<string>{ "60" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn hoạt động thường làm vào buổi sáng:",
                        Options = new List<string>{ "Đi học","Ngủ trưa","Ăn sáng" },
                        CorrectAnswers = new List<int>{ 0,2 },
                        QuestionType = "multiple_select"
                    },
                    new Question {
                        Text = "Buổi tối diễn ra trước buổi sáng. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Một tuần có mấy ngày?",
                        Options = new List<string>{ "5","6","7","Tất cả các đáp án trên" },
                        CorrectAnswers = new List<int>{ 2 },
                        QuestionType = "multiple_choice"
                    }
                },

                ["2"] = new List<Question>
                {
                    new Question {
                        Text = "Một năm có bao nhiêu tháng?",
                        Options = new List<string>{ "10","12","14" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Điền: 60 phút = __ giờ",
                        Options = new List<string>{ "1" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn các mốc thời gian trong ngày: sáng, trưa, tối",
                        Options = new List<string>{ "Sáng","Chiều","Tối","Trưa" },
                        CorrectAnswers = new List<int>{ 0,2,3 }, // Sáng, Tối, Trưa
                        QuestionType = "multiple_select"
                    },
                    new Question {
                        Text = "Buổi sáng diễn ra sau buổi tối. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Ngày có 24 giờ. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "multiple_choice"
                    }
                }
            };

            // =======================================================================================================
            // Chủ đề: Giải toán có lời văn đơn giản
            // =======================================================================================================
            toan["Giải toán có lời văn đơn giản"] = new Dictionary<string, List<Question>>(StringComparer.OrdinalIgnoreCase)
            {
                ["1"] = new List<Question>
                {
                    new Question {
                        Text = "Lan có 3 quả táo, mẹ cho thêm 2 quả. Lan có tất cả bao nhiêu quả?",
                        Options = new List<string>{ "4","5","6" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Điền số: Nam có 10 viên bi, cho bạn 4 viên. Nam còn __ viên bi.",
                        Options = new List<string>{ "6" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn phép tính đúng với bài toán: '3 + 2 = ?'",
                        Options = new List<string>{ "3+1","2+3","1+1" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Minh có 7 cái kẹo, cho Lan 2 cái, còn lại 5 cái. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Trong các phép tính sau, phép nào cho kết quả 6?",
                        Options = new List<string>{ "3+3","2+4","5+1","Tất cả các đáp án trên" },
                        CorrectAnswers = new List<int>{ 3 },
                        QuestionType = "multiple_choice"
                    }
                },

                ["2"] = new List<Question>
                {
                    new Question {
                        Text = "Huy có 8 viên bi, cho An 3 viên. Huy còn lại bao nhiêu viên?",
                        Options = new List<string>{ "5","6","4" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "multiple_choice"
                    },
                    new Question {
                        Text = "Điền: 4 + __ = 9",
                        Options = new List<string>{ "5" },
                        CorrectAnswers = new List<int>{ 0 },
                        QuestionType = "fill_blank"
                    },
                    new Question {
                        Text = "Chọn các phép tính có kết quả bằng 7:",
                        Options = new List<string>{ "5+2","4+3","6+1","8-1" },
                        CorrectAnswers = new List<int>{ 0,1,2,3 }, // Cả 4 đáp án đều bằng 7
                        QuestionType = "multiple_select"
                    },
                    new Question {
                        Text = "2 + 2 = 5. Đúng hay sai?",
                        Options = new List<string>{ "Đúng","Sai" },
                        CorrectAnswers = new List<int>{ 1 },
                        QuestionType = "true_false"
                    },
                    new Question {
                        Text = "Phép tính nào cho kết quả 12?",
                        Options = new List<string>{ "3+9","6+6","10+2","Tất cả các đáp án trên" },
                        CorrectAnswers = new List<int>{ 3 },
                        QuestionType = "multiple_choice"
                    }
                }
            };

            // Thêm môn Toán vào AllQuestions với key "toan"
            AllQuestions["toan"] = toan;
        }

        // Lấy câu hỏi bằng subject, topic, level
        public static List<Question>? GetQuestions(string subject, string topic, string level)
        {
            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(topic) || string.IsNullOrWhiteSpace(level))
                return null;

            // subject key không phân biệt hoa thường
            if (!AllQuestions.TryGetValue(subject, out var topicsBySubject))
                return null;

            if (!topicsBySubject.TryGetValue(topic, out var byLevel))
                return null;

            if (!byLevel.TryGetValue(level, out var questions))
                return null;

            return questions;
        }

        /// <summary>
        /// Hữu ích cho UI: trả về danh sách topic có trong 1 subject (không lọc theo level)
        /// </summary>
        public static List<string> GetTopicsForSubject(string subject)
        {
            if (string.IsNullOrWhiteSpace(subject)) return new List<string>();
            if (AllQuestions.TryGetValue(subject, out var topics)) return topics.Keys.ToList();
            return new List<string>();
        }

        /// <summary>
        /// Phương thức được thêm vào để lọc các Chủ đề chỉ có câu hỏi cho Level (Lớp) đã chọn.
        /// </summary>
        /// <param name="subject">Môn học</param>
        /// <param name="level">Lớp học ("1" hoặc "2")</param>
        /// <returns>Danh sách các Chủ đề có câu hỏi cho lớp học đó.</returns>
        public static List<string> GetTopicsForSubjectAndLevel(string subject, string level)
        {
            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(level))
                return new List<string>();

            // subject key không phân biệt hoa thường
            if (!AllQuestions.TryGetValue(subject, out var topicsBySubject))
                return new List<string>();

            var topicsForLevel = new List<string>();

            // Duyệt qua tất cả các chủ đề trong môn học
            foreach (var topic in topicsBySubject.Keys)
            {
                // Kiểm tra xem chủ đề này có chứa level (lớp) cụ thể không VÀ có câu hỏi không
                if (topicsBySubject.TryGetValue(topic, out var byLevel) &&
                    byLevel.TryGetValue(level, out var questions) &&
                    questions.Any()) // Đảm bảo danh sách câu hỏi không rỗng
                {
                    topicsForLevel.Add(topic);
                }
            }

            return topicsForLevel;
        }


        // Hữu ích cho UI: trả về các level có sẵn cho subject + topic
        public static List<string> GetLevelsForSubjectTopic(string subject, string topic)
        {
            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(topic)) return new List<string>();
            if (AllQuestions.TryGetValue(subject, out var topics) && topics.TryGetValue(topic, out var byLevel))
                return byLevel.Keys.ToList();
            return new List<string>();
        }

        // Backwards-compat: cố tìm topic trên tất cả subject (nếu gọi theo kiểu cũ)
        public static List<Question>? GetQuestionsByTopicAcrossSubjects(string topic, string level)
        {
            if (string.IsNullOrWhiteSpace(topic) || string.IsNullOrWhiteSpace(level)) return null;
            foreach (var subj in AllQuestions.Values)
            {
                if (subj.TryGetValue(topic, out var byLevel) && byLevel.TryGetValue(level, out var qs))
                    return qs;
            }
            return null;
        }
    }
}