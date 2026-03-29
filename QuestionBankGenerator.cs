using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace QuizzApp
{
    internal static class QuestionBankGenerator
    {
        private const string FilePath = "questions.json";

        public static void GenerateIfMissing()
        {
            try
            {
                if (File.Exists(FilePath)) return;
                var data = GenerateAll();
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch
            {
                // ignore any error; the app will still run with built-in QuestionBank
            }
        }

        public static void ForceRegenerate(bool backup = true)
        {
            try
            {
                if (backup && File.Exists(FilePath))
                {
                    var ts = DateTime.Now.ToString("yyyyMMdd-HHmmss");
                    var bak = Path.Combine(Path.GetDirectoryName(FilePath) ?? string.Empty,
                                            $"questions.backup-{ts}.json");
                    File.Copy(FilePath, bak, overwrite: false);
                }

                var data = GenerateAll();
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch
            {
            }
        }

        private static List<StoredQuestion> GenerateAll()
        {
            var list = new List<StoredQuestion>(capacity: 12 * 4 * 20);

            for (int level = 1; level <= 12; level++)
            {
                var topicsForLevel = GetTopicsForGrade(level);

                for (int topicIndex = 0; topicIndex < topicsForLevel.Length; topicIndex++)
                {
                    string topic = topicsForLevel[topicIndex];
                    var questions = GenerateQuestionsForTopic(level, topicIndex, topic);
                    foreach (var q in questions)
                    {
                        list.Add(new StoredQuestion
                        {
                            Subject = "toan",
                            Level = level.ToString(),
                            Topic = topic,
                            Question = q
                        });
                    }
                }
            }

            // ===== English (tienganh) =====
            for (int level = 1; level <= 12; level++)
            {
                var topicsForLevel = GetEnglishTopicsForGrade(level);
                for (int topicIndex = 0; topicIndex < topicsForLevel.Length; topicIndex++)
                {
                    string topic = topicsForLevel[topicIndex];
                    var questions = GenerateEnglishQuestionsForTopic(level, topicIndex, topic);
                    foreach (var q in questions)
                    {
                        list.Add(new StoredQuestion
                        {
                            Subject = "tienganh",
                            Level = level.ToString(),
                            Topic = topic,
                            Question = q
                        });
                    }
                }
            }

            // ===== Physics (vatly) =====
            for (int level = 1; level <= 12; level++)
            {
                var topicsForLevel = GetPhysicsTopicsForGrade(level);
                for (int topicIndex = 0; topicIndex < topicsForLevel.Length; topicIndex++)
                {
                    string topic = topicsForLevel[topicIndex];
                    var questions = GenerateGenericConceptQuestions(level, topicIndex, topic, subjectCode: "vatly");
                    foreach (var q in questions)
                    {
                        list.Add(new StoredQuestion
                        {
                            Subject = "vatly",
                            Level = level.ToString(),
                            Topic = topic,
                            Question = q
                        });
                    }
                }
            }

            // ===== Chemistry (hoahoc) =====
            for (int level = 1; level <= 12; level++)
            {
                var topicsForLevel = GetChemistryTopicsForGrade(level);
                for (int topicIndex = 0; topicIndex < topicsForLevel.Length; topicIndex++)
                {
                    string topic = topicsForLevel[topicIndex];
                    var questions = GenerateGenericConceptQuestions(level, topicIndex, topic, subjectCode: "hoahoc");
                    foreach (var q in questions)
                    {
                        list.Add(new StoredQuestion
                        {
                            Subject = "hoahoc",
                            Level = level.ToString(),
                            Topic = topic,
                            Question = q
                        });
                    }
                }
            }

            // ===== History (lichsu) =====
            for (int level = 1; level <= 12; level++)
            {
                var topicsForLevel = GetHistoryTopicsForGrade(level);
                for (int topicIndex = 0; topicIndex < topicsForLevel.Length; topicIndex++)
                {
                    string topic = topicsForLevel[topicIndex];
                    var questions = GenerateGenericConceptQuestions(level, topicIndex, topic, subjectCode: "lichsu");
                    foreach (var q in questions)
                    {
                        list.Add(new StoredQuestion
                        {
                            Subject = "lichsu",
                            Level = level.ToString(),
                            Topic = topic,
                            Question = q
                        });
                    }
                }
            }

            // ===== Geography (dialy) =====
            for (int level = 1; level <= 12; level++)
            {
                var topicsForLevel = GetGeographyTopicsForGrade(level);
                for (int topicIndex = 0; topicIndex < topicsForLevel.Length; topicIndex++)
                {
                    string topic = topicsForLevel[topicIndex];
                    var questions = GenerateGenericConceptQuestions(level, topicIndex, topic, subjectCode: "dialy");
                    foreach (var q in questions)
                    {
                        list.Add(new StoredQuestion
                        {
                            Subject = "dialy",
                            Level = level.ToString(),
                            Topic = topic,
                            Question = q
                        });
                    }
                }
            }

            return list;
        }

        // Chủ đề theo từng lớp dựa trên yêu cầu người dùng
        private static string[] GetTopicsForGrade(int grade)
        {
            // Tiểu học 1–5
            if (grade == 1) return new[] { "Số đến 100", "Cộng – Trừ phạm vi 100", "So sánh số", "Phép tính đơn giản" };
            if (grade == 2) return new[] { "Số đến 1000", "Nhân – Chia phạm vi 100", "Bảng cửu chương", "Số chẵn – lẻ" };
            if (grade == 3) return new[] { "Số có nhiều chữ số", "Chia hết – chia có dư", "Phân số đơn giản", "Biểu thức số học" };
            if (grade == 4) return new[] { "Phân số mở rộng", "Hỗn số", "Tính với phân số", "Số thập phân cơ bản" };
            if (grade == 5) return new[] { "Số thập phân", "Tỉ số – Phần trăm", "Biểu thức số học", "Làm quen với biến (x)" };

            // THCS 6–9
            if (grade == 6) return new[] { "Số nguyên – hữu tỉ", "Lũy thừa", "Thứ tự phép tính", "Biểu thức số học" };
            if (grade == 7) return new[] { "Biểu thức đại số", "Đa thức", "Hằng đẳng thức đáng nhớ", "Phân thức đại số" };
            if (grade == 8) return new[] { "PT bậc nhất 1 ẩn", "Hệ PT bậc nhất 2 ẩn", "Hằng đẳng thức mở rộng", "Bất phương trình đơn giản" };
            if (grade == 9) return new[] { "Căn bậc hai", "PT bậc hai 1 ẩn", "Hệ phương trình", "BPT bậc nhất 2 ẩn" };

            // THPT 10–12
            if (grade == 10) return new[] { "Mệnh đề – Tập hợp", "Hàm số bậc nhất/bậc hai", "PT/BPT bậc nhất – bậc hai", "Giá trị tuyệt đối – Dấu tam thức" };
            if (grade == 11) return new[] { "Hàm số lượng giác", "PT lượng giác", "Dãy số – CSC/CSN", "Nhị thức Newton – Tổ hợp – Xác suất" };
            if (grade == 12) return new[] { "Hàm mũ – Logarit", "PT/BPT mũ – logarit", "Giới hạn – Đạo hàm – Cực trị", "Tích phân – Số phức" };

            return Array.Empty<string>();
        }

        // Physics topics per grade
        private static string[] GetPhysicsTopicsForGrade(int grade)
        {
            if (grade == 6) return new[] { "Đo lường cơ bản", "Lực", "Áp suất", "Đòn bẩy" };
            if (grade == 7) return new[] { "Âm học", "Quang học", "Điện học đơn giản", "Thấu kính & Gương" };
            if (grade == 8) return new[] { "Cơ học cơ bản", "Nhiệt học", "Công & Công suất", "Cơ năng" };
            if (grade == 9) return new[] { "Định luật Ôm", "Công suất & Công điện", "Điện từ học", "Cảm ứng điện từ" };
            if (grade == 10) return new[] { "Động học", "Định luật Newton", "Bảo toàn NL & ĐL", "Chuyển động tròn" };
            if (grade == 11) return new[] { "Điện học & Từ trường", "Cảm ứng điện từ", "Dao động – Sóng cơ", "Âm học" };
            if (grade == 12) return new[] { "Dao động – Sóng điện từ", "Mạch LC", "Sóng ánh sáng", "Lượng tử & Hạt nhân" };
            return Array.Empty<string>();
        }

        // Chemistry topics per grade
        private static string[] GetChemistryTopicsForGrade(int grade)
        {
            if (grade == 8) return new[] { "Nguyên tử & Nguyên tố", "Công thức hóa học", "Phản ứng hóa học", "Bảo toàn khối lượng" };
            if (grade == 9) return new[] { "Kim loại", "Phi kim", "Hợp chất vô cơ", "Phản ứng cơ bản" };
            if (grade == 10) return new[] { "Cấu tạo nguyên tử", "Bảng tuần hoàn", "Liên kết hóa học", "Oxi hóa – Khử" };
            if (grade == 11) return new[] { "Vô cơ nâng cao", "Hữu cơ cơ bản", "Halogen – Oxi – Lưu huỳnh", "Nitơ – Photpho – Cacbon – Silic" };
            if (grade == 12) return new[] { "Hữu cơ nâng cao", "Este – Lipit – Cacbohiđrat", "Amin – Protein – Polime", "Vô cơ luyện thi" };
            return Array.Empty<string>();
        }

        // History topics per grade
        private static string[] GetHistoryTopicsForGrade(int grade)
        {
            if (grade == 6) return new[] { "Thế giới cổ đại", "Việt Nam cổ đại", "Bắc thuộc", "Văn Lang – Âu Lạc" };
            if (grade == 7) return new[] { "Trung đại thế giới", "VN phong kiến tự chủ", "Ngô – Đinh – Tiền Lê – Lý", "Trần – Hồ" };
            if (grade == 8) return new[] { "Cận đại thế giới", "VN TK XIX – Pháp xâm lược", "Đế quốc chủ nghĩa", "Công nghiệp hóa" };
            if (grade == 9) return new[] { "Hiện đại thế giới", "VN 1919–2000", "Kháng chiến chống Pháp – Mỹ", "Đổi mới" };
            if (grade == 10) return new[] { "Cổ – Trung đại hệ thống", "VN đến TK XV", "Thế giới cổ – trung", "Cơ sở hình thành dân tộc" };
            if (grade == 11) return new[] { "Cận đại thế giới", "Phong trào cách mạng", "Chủ nghĩa tư bản", "VN TK XIX – đầu TK XX" };
            if (grade == 12) return new[] { "Hiện đại thế giới 1945–2000", "Việt Nam 1930–2000", "Luyện thi THPTQG (Sử)", "Sự kiện tiêu biểu" };
            return Array.Empty<string>();
        }

        // Geography topics per grade
        private static string[] GetGeographyTopicsForGrade(int grade)
        {
            if (grade == 6) return new[] { "Trái đất & Bản đồ", "Chuyển động Trái đất", "Cấu trúc vỏ địa lý", "Kí hiệu bản đồ" };
            if (grade == 7) return new[] { "Tự nhiên thế giới", "Kinh tế – xã hội thế giới", "Châu lục", "Dân cư – đô thị" };
            if (grade == 8) return new[] { "Tự nhiên Việt Nam", "Kinh tế Việt Nam", "Miền Bắc – Trung – Nam", "Tài nguyên – Môi trường" };
            if (grade == 9) return new[] { "Kinh tế – xã hội Việt Nam", "Ngành kinh tế", "Vùng kinh tế", "Dân cư – Lao động" };
            if (grade == 10) return new[] { "Địa lý tự nhiên đại cương", "Khí quyển – Thủy quyển", "Thạch quyển – Sinh quyển", "Vũ trụ" };
            if (grade == 11) return new[] { "Địa lý KT–XH thế giới", "Nông – Công – Dịch vụ", "Khu vực kinh tế", "Thương mại – Đầu tư" };
            if (grade == 12) return new[] { "Địa lý Việt Nam nâng cao", "Dân cư – Kinh tế", "Vùng lãnh thổ", "Luyện thi THPTQG (Địa)" };
            return Array.Empty<string>();
        }

        // English topics per grade based on user's specification
        private static string[] GetEnglishTopicsForGrade(int grade)
        {
            // Primary 1–5
            if (grade == 1) return new[] { "Alphabet & Numbers", "Colors & Objects", "Greetings", "Classroom Vocabulary" };
            if (grade == 2) return new[] { "Family & School", "Animals", "Food", "Present Simple" };
            if (grade == 3) return new[] { "Present Continuous", "Describing People/Things", "Daily Activities", "Simple Questions" };
            if (grade == 4) return new[] { "Past Simple", "Past Events", "Adjective Comparison", "Story Sequences" };
            if (grade == 5) return new[] { "Future Simple", "Present Perfect (Intro)", "Short Paragraph Writing", "Mixed Tenses (A1-A2)" };

            // Lower secondary 6–9
            if (grade == 6) return new[] { "Present Simple/Continuous Review", "Hobbies & Habits", "School Topics", "Vocabulary Expansion" };
            if (grade == 7) return new[] { "Past Simple", "Near Future", "Travel/Entertainment/Health", "Writing 60–80 words" };
            if (grade == 8) return new[] { "Present Perfect", "Conditionals Type 1-2", "Environment/Science/Society", "Emails/Letters" };
            if (grade == 9) return new[] { "Tense Review", "Passive Voice", "Advanced Conditionals", "Writing 100–120 words" };

            // Upper secondary 10–12
            if (grade == 10) return new[] { "Perfect Continuous", "Conditionals Type 3", "Advanced Comparisons", "Short Essays" };
            if (grade == 11) return new[] { "Reported Speech", "Relative Clauses", "Advanced Passive", "Essay 150–200 words" };
            if (grade == 12) return new[] { "Core Grammar (tenses/clauses)", "Modals & Conditionals & Reported", "Reading/Grammar/Writing/Listening", "Long Essays & Exam Prep" };

            return Array.Empty<string>();
        }

        // Tạo 20 câu hỏi trộn dạng cho mỗi chủ đề của 1 lớp
        private static List<Question> GenerateQuestionsForTopic(int level, int topicIndex, string topicName)
        {
            var qs = new List<Question>(capacity: 20);

            int baseA = Math.Max(2, level);
            int baseB = Math.Max(3, level + 1);
            int a = baseA * 2;
            int b = baseB * 3;
            int c = level + 4;
            int d = level * 2 + 5;
            // Sinh 20 câu: 5 MC + 5 FillBlank + 5 MultiSelect + 5 TrueFalse (nội dung số học phù hợp độ khó)
            for (int i = 0; i < 5; i++)
            {
                int x = a + i + level;
                int y = b - i;
                // Multiple choice: cộng/nhân hoặc đánh giá biểu thức
                if (topicIndex <= 1)
                {
                    int ans = x + y;
                    qs.Add(new Question
                    {
                        Text = $"Tính: {x} + {y} = ?",
                        Options = new List<string> { (ans - 2).ToString(), ans.ToString(), (ans + 1).ToString(), (ans + 3).ToString() },
                        CorrectAnswers = new List<int> { 1 },
                        QuestionType = "multiple_choice"
                    });
                }
                else
                {
                    int p = baseA + i;
                    int q = baseB + (i % 3);
                    int ans = p * q;
                    qs.Add(new Question
                    {
                        Text = $"Tính: {p} × {q} = ?",
                        Options = new List<string> { (ans - p).ToString(), (ans + p).ToString(), ans.ToString(), (ans + q).ToString() },
                        CorrectAnswers = new List<int> { 2 },
                        QuestionType = "multiple_choice"
                    });
                }
            }

            for (int i = 0; i < 5; i++)
            {
                int m = d + i;
                int n = c + i;
                if (topicIndex <= 1)
                {
                    int ans = m - n;
                    qs.Add(new Question
                    {
                        Text = $"Điền số: {m} - {n} = __",
                        Options = new List<string> { ans.ToString() },
                        CorrectAnswers = new List<int> { 0 },
                        QuestionType = "fill_blank"
                    });
                }
                else
                {
                    int dividend = (baseB + i) * (level + 2);
                    int divisor = baseB + (i % 2);
                    int ans = dividend / divisor;
                    qs.Add(new Question
                    {
                        Text = $"Điền số: {dividend} ÷ {divisor} = __",
                        Options = new List<string> { ans.ToString() },
                        CorrectAnswers = new List<int> { 0 },
                        QuestionType = "fill_blank"
                    });
                }
            }

            for (int i = 0; i < 5; i++)
            {
                int s = a + i;
                var opts = new List<string> { (s - 1).ToString(), s.ToString(), (s + 1).ToString(), (s + 2).ToString(), (s + 3).ToString() };
                var correctIdx = opts.Select((val, idx) => (val: int.Parse(val), idx))
                                     .Where(x => x.val % 2 == 0)
                                     .Select(x => x.idx)
                                     .ToList();
                qs.Add(new Question
                {
                    Text = $"Chọn tất cả số chẵn: {string.Join(", ", opts)}",
                    Options = opts,
                    CorrectAnswers = correctIdx,
                    QuestionType = "multiple_select"
                });
            }

            for (int i = 0; i < 5; i++)
            {
                bool isTrue = ((level + i + topicIndex) % 2 == 0);
                string stmt = isTrue ? $"{a+i} + {b-i} > {a + b - 1}" : $"{a+i} + {b-i} < {a + b - 1}";
                qs.Add(new Question
                {
                    Text = stmt + ". Đúng hay sai?",
                    Options = new List<string> { "Đúng", "Sai" },
                    CorrectAnswers = new List<int> { isTrue ? 0 : 1 },
                    QuestionType = "true_false"
                });
            }

            return qs;
        }

        // Generic concept generator for Physics/Chemistry/History/Geography (20 questions/topic)
        private static List<Question> GenerateGenericConceptQuestions(int level, int topicIndex, string topicName, string subjectCode)
        {
            var qs = new List<Question>(capacity: 20);

            // 1) 5 multiple-choice
            for (int i = 0; i < 5; i++)
            {
                var opts = new List<string> { "Đúng", "Sai", topicName, "Không xác định" };
                qs.Add(new Question
                {
                    Text = $"Chủ đề: {topicName}. Thuật ngữ nào phù hợp nhất?",
                    Options = opts,
                    CorrectAnswers = new List<int> { 2 },
                    QuestionType = "multiple_choice"
                });
            }

            // 2) 5 fill_blank
            for (int i = 0; i < 5; i++)
            {
                qs.Add(new Question
                {
                    Text = $"Điền khuyết liên quan tới '{topicName}': __",
                    Options = new List<string> { topicName },
                    CorrectAnswers = new List<int> { 0 },
                    QuestionType = "fill_blank"
                });
            }

            // 3) 5 multiple_select
            for (int i = 0; i < 5; i++)
            {
                var opts = new List<string> { $"{topicName} – khía cạnh khoa học", $"{topicName} – khía cạnh xã hội", "Tất cả đều sai", "Không xác định" };
                var correct = new List<int> { 0, 1 };
                qs.Add(new Question
                {
                    Text = $"Chọn nhận định đúng về '{topicName}'",
                    Options = opts,
                    CorrectAnswers = correct,
                    QuestionType = "multiple_select"
                });
            }

            // 4) 5 true_false
            for (int i = 0; i < 5; i++)
            {
                bool isTrue = (i % 2 == 0);
                string stmt = isTrue ? $"{topicName} thuộc môn {subjectCode}." : $"{topicName} không thuộc môn {subjectCode}.";
                qs.Add(new Question
                {
                    Text = stmt + " Đúng hay sai?",
                    Options = new List<string> { "Đúng", "Sai" },
                    CorrectAnswers = new List<int> { isTrue ? 0 : 1 },
                    QuestionType = "true_false"
                });
            }

            return qs;
        }

        // Generate 20 English questions for a topic at a given grade
        private static List<Question> GenerateEnglishQuestionsForTopic(int level, int topicIndex, string topicName)
        {
            var qs = new List<Question>(capacity: 20);

            // Build some word banks
            var colors = new[] { "red", "blue", "green", "yellow", "black", "white" };
            var animals = new[] { "cat", "dog", "bird", "fish", "lion", "tiger" };
            var foods = new[] { "apple", "bread", "rice", "milk", "noodles", "banana" };

            // 1) 5 multiple choice (vocab/grammar)
            for (int i = 0; i < 5; i++)
            {
                // Simple present vs present continuous vs past simple depending on level
                string s1 = level <= 5 ? "I ____ to school." : (level <= 9 ? "He ____ football now." : "They ____ the project yesterday.");
                var opts = level <= 5
                    ? new List<string> { "go", "goes", "going", "went" }
                    : (level <= 9 ? new List<string> { "plays", "play", "is playing", "played" } : new List<string> { "finish", "finished", "finishes", "was finishing" });
                int correct = level <= 5 ? 0 : (level <= 9 ? 2 : 1);
                qs.Add(new Question
                {
                    Text = s1,
                    Options = opts,
                    CorrectAnswers = new List<int> { correct },
                    QuestionType = "multiple_choice"
                });
            }

            // 2) 5 fill_blank (vocabulary)
            for (int i = 0; i < 5; i++)
            {
                string answer = (i % 3 == 0) ? colors[i % colors.Length] : ((i % 3 == 1) ? animals[i % animals.Length] : foods[i % foods.Length]);
                qs.Add(new Question
                {
                    Text = $"Fill in the blank: This is a ____.",
                    Options = new List<string> { answer },
                    CorrectAnswers = new List<int> { 0 },
                    QuestionType = "fill_blank"
                });
            }

            // 3) 5 multiple_select (choose all correct words)
            for (int i = 0; i < 5; i++)
            {
                var opts = new List<string> { "am", "is", "are", "be" };
                var correctIdx = new List<int> { 0, 1, 2 }; // valid present forms
                qs.Add(new Question
                {
                    Text = "Select all correct present forms of 'to be'",
                    Options = opts,
                    CorrectAnswers = correctIdx,
                    QuestionType = "multiple_select"
                });
            }

            // 4) 5 true_false (grammar statements)
            for (int i = 0; i < 5; i++)
            {
                bool isTrue = (i % 2 == 0);
                string stmt = isTrue ? "Present Simple is used for habits." : "Past Simple describes future plans.";
                qs.Add(new Question
                {
                    Text = stmt + " True or False?",
                    Options = new List<string> { "True", "False" },
                    CorrectAnswers = new List<int> { isTrue ? 0 : 1 },
                    QuestionType = "true_false"
                });
            }

            return qs;
        }
    }
}
