using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using System.Text.Json;

namespace QuizzApp
{
    public partial class AddQuestionWindow : Window
    {
        public StoredQuestion? Result { get; private set; }
        public Question? NewQuestion => Result?.Question;

        private readonly bool _isEdit;
        private List<StoredQuestion> _storedQuestions = new();
        // Step wizard removed; single-view selection

        public AddQuestionWindow(StoredQuestion? existing = null)
        {
            InitializeComponent();
            _isEdit = existing != null;
            InitCombos();
            // Select first subject by default if none typed and items exist
            if (string.IsNullOrWhiteSpace(SubjectBox.Text) && SubjectBox.Items.Count > 0 && SubjectBox.SelectedIndex < 0)
            {
                SubjectBox.SelectedIndex = 0;
            }
            // Populate topics immediately for the current subject
            var initSubject = (SubjectBox.SelectedItem?.ToString() ?? SubjectBox.Text ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(initSubject))
            {
                PopulateTopicsForSubject(initSubject);
            }
            if (existing != null) LoadExisting(existing);
            // Apply type-specific UI hints
            UpdateTypeUI();
        }

        private void InitCombos()
        {
            // Subject suggestions from QuestionBank
            var subjects = QuestionBank.AllQuestions?.Keys?.ToList() ?? new List<string>();
            foreach (var s in subjects)
                SubjectBox.Items.Add(s);

            // Level 1-12
            for (int i = 1; i <= 12; i++) LevelBox.Items.Add(i.ToString());

            // Topic suggestions will be populated when subject changes
            SubjectBox.SelectionChanged += SubjectBox_SelectionChanged;
            LevelBox.SelectionChanged += LevelBox_SelectionChanged;
            SubjectBox.LostFocus += (s, e) =>
            {
                // If user typed subject manually, refresh topics
                var subject = (SubjectBox.SelectedItem?.ToString() ?? SubjectBox.Text ?? string.Empty).Trim();
                PopulateTopicsForSubject(subject);
            };

            TopicBox.GotFocus += (s, e) =>
            {
                var subject = (SubjectBox.SelectedItem?.ToString() ?? SubjectBox.Text ?? string.Empty).Trim();
                if (TopicBox.Items.Count == 0 && !string.IsNullOrWhiteSpace(subject))
                {
                    PopulateTopicsForSubject(subject);
                }
            };

            // Default select type
            if (TypeBox.Items.Count > 0 && TypeBox.SelectedIndex < 0)
                TypeBox.SelectedIndex = 0;

            // Load stored questions once
            LoadStoredQuestions();
        }

        private void SubjectBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var subject = (SubjectBox.SelectedItem?.ToString() ?? SubjectBox.Text ?? string.Empty).Trim();
            PopulateTopicsForSubject(subject);
        }

        private void LevelBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var subject = (SubjectBox.SelectedItem?.ToString() ?? SubjectBox.Text ?? string.Empty).Trim();
            PopulateTopicsForSubject(subject);
        }

        private void LoadExisting(StoredQuestion existing)
        {
            SubjectBox.Text = existing.Subject;
            LevelBox.SelectedItem = existing.Level;
            // Populate topics for the subject so dropdown shows existing list
            PopulateTopicsForSubject(existing.Subject);
            TopicBox.Text = existing.Topic;
            // Chọn item theo Tag (mã loại) để hỗ trợ hiển thị tiếng Việt
            var byTag = TypeBox.Items.OfType<ComboBoxItem>().FirstOrDefault(i =>
                string.Equals(i.Tag?.ToString(), existing.Question.QuestionType, StringComparison.OrdinalIgnoreCase));
            if (byTag != null) TypeBox.SelectedItem = byTag;
            else
            {
                // Fallback: so sánh theo Content nếu Tag không có
                TypeBox.SelectedItem = TypeBox.Items.OfType<ComboBoxItem>().FirstOrDefault(i =>
                    string.Equals(i.Content?.ToString(), existing.Question.QuestionType, StringComparison.OrdinalIgnoreCase));
            }
            QuestionText.Text = existing.Question.Text;
            if (existing.Question.Options != null && existing.Question.Options.Count > 0)
            {
                OptionsText.Text = string.Join(Environment.NewLine, existing.Question.Options);
            }
            if (existing.Question.CorrectAnswers != null && existing.Question.CorrectAnswers.Count > 0)
            {
                CorrectIndices.Text = string.Join(",", existing.Question.CorrectAnswers);
            }
            UpdateTypeUI();
        }

        private void LoadStoredQuestions()
        {
            try
            {
                if (File.Exists("questions.json"))
                {
                    var json = File.ReadAllText("questions.json");
                    _storedQuestions = JsonSerializer.Deserialize<List<StoredQuestion>>(json) ?? new List<StoredQuestion>();
                }
                else
                {
                    _storedQuestions = new List<StoredQuestion>();
                }
            }
            catch
            {
                _storedQuestions = new List<StoredQuestion>();
            }
        }

        private void PopulateTopicsForSubject(string subject)
        {
            TopicBox.Items.Clear();
            if (string.IsNullOrWhiteSpace(subject)) return;
            var level = (LevelBox.SelectedItem?.ToString() ?? LevelBox.Text ?? string.Empty).Trim();

            // Topics from runtime QuestionBank
            var topics = new HashSet<string>(QuestionBank.GetTopicsForSubject(subject) ?? new List<string>());

            // Merge topics from stored questions.json
            if (_storedQuestions != null && _storedQuestions.Count > 0)
            {
                foreach (var tq in _storedQuestions.Where(q =>
                            string.Equals(q.Subject, subject, StringComparison.OrdinalIgnoreCase)
                            && (string.IsNullOrWhiteSpace(level) || string.Equals(q.Level, level, StringComparison.OrdinalIgnoreCase))))
                {
                    if (!string.IsNullOrWhiteSpace(tq.Topic)) topics.Add(tq.Topic);
                }
            }
            foreach (var t in topics.OrderBy(x => x)) TopicBox.Items.Add(t);
        }

        private void RefreshTopics_Click(object sender, RoutedEventArgs e)
        {
            var subject = (SubjectBox.SelectedItem?.ToString() ?? SubjectBox.Text ?? string.Empty).Trim();
            PopulateTopicsForSubject(subject);
        }

        private void TypeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateTypeUI();
        }

        private void UpdateTypeUI()
        {
            // Đọc mã loại từ Tag; nếu không có thì dùng Content
            var type = (TypeBox.SelectedItem as ComboBoxItem)?.Tag?.ToString()
                       ?? (TypeBox.SelectedItem as ComboBoxItem)?.Content?.ToString()
                       ?? "multiple_choice";
            // Defaults
            OptionsLabel.Text = "Các phương án (mỗi dòng 1 đáp án) *";
            OptionsHelp.Text = "Ví dụ: A\\nB\\nC";
            OptionsText.IsEnabled = true;
            OptionsText.ToolTip = null;
            CorrectLabel.Text = "Đáp án đúng (theo chỉ số 0-based) *";
            CorrectHelp.Text = "Ví dụ: 1 hoặc 0,2";
            TypeDescription.Text = string.Empty;

            if (type == "true_false")
            {
                TypeDescription.Text = "Dạng Đúng/Sai: hệ thống tự có 2 phương án 'Đúng' và 'Sai'.";
                OptionsLabel.Text = "Phương án";
                OptionsHelp.Text = "Không cần nhập (hệ thống dùng Đúng/Sai).";
                OptionsText.IsEnabled = false;
                OptionsText.ToolTip = "Không cần nhập phương án cho dạng Đúng/Sai";
                CorrectLabel.Text = "Đáp án đúng (0: Đúng, 1: Sai) *";
                CorrectHelp.Text = "Ví dụ: 0 hoặc 1";
            }
            else if (type == "fill_blank")
            {
                TypeDescription.Text = "Điền vào chỗ trống: hãy nhập 1 dòng duy nhất là đáp án đúng.";
                OptionsLabel.Text = "Đáp án đúng (nhập đúng 1 dòng) *";
                OptionsHelp.Text = "Ví dụ: Hà Nội";
                // CorrectIndices với fill_blank luôn là 0 trong logic lưu, nên có thể gợi ý
                CorrectLabel.Text = "Chỉ số đáp án đúng";
                CorrectHelp.Text = "Luôn là 0 (không cần nhập nếu để trống).";
            }
            else if (type == "multiple_select")
            {
                TypeDescription.Text = "Chọn nhiều đáp án: nhập >=2 phương án; trong 'Đáp án đúng' nhập nhiều chỉ số, cách nhau bởi dấu phẩy.";
                CorrectHelp.Text = "Ví dụ: 0,2";
            }
            else // multiple_choice
            {
                TypeDescription.Text = "Một đáp án đúng: nhập >=2 phương án; trong 'Đáp án đúng' nhập 1 chỉ số.";
                CorrectHelp.Text = "Ví dụ: 1";
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var subject = (SubjectBox.SelectedItem?.ToString() ?? SubjectBox.Text ?? string.Empty).Trim();
            var level = (LevelBox.SelectedItem?.ToString() ?? LevelBox.Text ?? string.Empty).Trim();
            var topic = (TopicBox.SelectedItem?.ToString() ?? TopicBox.Text ?? string.Empty).Trim();
            // Lấy mã loại từ Tag để không phụ thuộc nhãn tiếng Việt
            var type = (TypeBox.SelectedItem as ComboBoxItem)?.Tag?.ToString()
                       ?? (TypeBox.SelectedItem as ComboBoxItem)?.Content?.ToString()
                       ?? "multiple_choice";
            var text = (QuestionText.Text ?? string.Empty).Trim();
            var optionsLines = (OptionsText.Text ?? string.Empty).Replace("\r", string.Empty)
                               .Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
            var correctText = (CorrectIndices.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(level) || string.IsNullOrWhiteSpace(topic))
            {
                ModernMessageBox.ShowDialog("Thiếu thông tin", "Vui lòng nhập đầy đủ Môn, Lớp và Chủ đề", owner: this);
                return;
            }
            if (string.IsNullOrWhiteSpace(text))
            {
                ModernMessageBox.ShowDialog("Thiếu nội dung", "Vui lòng nhập nội dung câu hỏi", owner: this);
                return;
            }

            var q = new Question
            {
                Text = text,
                QuestionType = type,
                Options = new List<string>(),
                CorrectAnswers = new List<int>()
            };

            if (type == "true_false")
            {
                q.Options = new List<string> { "Đúng", "Sai" };
                // correctText should be 0 or 1
                if (!Regex.IsMatch(correctText, @"^\s*[01]\s*$"))
                {
                    ModernMessageBox.ShowDialog("Sai định dạng", "Với câu hỏi Đúng/Sai, chỉ số đúng phải là 0 hoặc 1", owner: this);
                    return;
                }
                q.CorrectAnswers = new List<int> { int.Parse(correctText.Trim()) };
            }
            else if (type == "fill_blank")
            {
                // For fill_blank, we expect exactly one option which is the correct answer text
                if (optionsLines.Count == 0)
                {
                    ModernMessageBox.ShowDialog("Thiếu đáp án", "Với điền vào chỗ trống, hãy nhập 1 dòng đáp án đúng trong phần phương án", owner: this);
                    return;
                }
                q.Options = new List<string> { optionsLines[0] };
                q.CorrectAnswers = new List<int> { 0 };
            }
            else // multiple_choice or multiple_select
            {
                if (optionsLines.Count < 2)
                {
                    ModernMessageBox.ShowDialog("Thiếu phương án", "Hãy nhập ít nhất 2 phương án", owner: this);
                    return;
                }
                q.Options = optionsLines.ToList();
                if (string.IsNullOrWhiteSpace(correctText))
                {
                    ModernMessageBox.ShowDialog("Thiếu đáp án", "Hãy nhập chỉ số đáp án đúng, ví dụ: 1 hoặc 0,2", owner: this);
                    return;
                }
                try
                {
                    var parts = correctText.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                            .Select(p => int.Parse(p.Trim()))
                                            .ToList();
                    if (parts.Any(i => i < 0 || i >= q.Options.Count))
                    {
                        ModernMessageBox.ShowDialog("Ngoài phạm vi", "Chỉ số đáp án đúng nằm ngoài phạm vi", owner: this);
                        return;
                    }
                    q.CorrectAnswers = parts;
                }
                catch
                {
                    ModernMessageBox.ShowDialog("Sai định dạng", "Định dạng chỉ số đáp án đúng không hợp lệ", owner: this);
                    return;
                }
            }

            Result = new StoredQuestion
            {
                Subject = subject,
                Level = level,
                Topic = topic,
                Question = q
            };

            DialogResult = true;
            Close();
        }
    }
}
