using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using QuizzApp.Models;
using QuizzApp.Services;

namespace QuizzApp.ViewModels
{
    /// <summary>
    /// ViewModel cho màn hình kết quả thi với tích hợp AI giải thích
    /// </summary>
    public class ExamResultViewModel : ViewModelBase
    {
        private readonly IAiService _aiService;
        private readonly ExamResult _examResult;
        private readonly bool _showAnswers;

        #region Properties

        // Thông tin đề thi
        private string _examName = string.Empty;
        public string ExamName
        {
            get => _examName;
            set => SetProperty(ref _examName, value);
        }

        // Điểm số
        private double _score;
        public double Score
        {
            get => _score;
            set => SetProperty(ref _score, value);
        }

        // Xếp loại
        private string _grade = string.Empty;
        public string Grade
        {
            get => _grade;
            set => SetProperty(ref _grade, value);
        }

        // Màu xếp loại
        private Brush _gradeBrush = Brushes.Gray;
        public Brush GradeBrush
        {
            get => _gradeBrush;
            set => SetProperty(ref _gradeBrush, value);
        }

        // Số câu đúng
        private int _correctAnswers;
        public int CorrectAnswers
        {
            get => _correctAnswers;
            set => SetProperty(ref _correctAnswers, value);
        }

        // Số câu sai
        private int _wrongAnswers;
        public int WrongAnswers
        {
            get => _wrongAnswers;
            set => SetProperty(ref _wrongAnswers, value);
        }

        // Thời gian làm bài
        private string _timeSpent = "00:00";
        public string TimeSpent
        {
            get => _timeSpent;
            set => SetProperty(ref _timeSpent, value);
        }

        // Hiển thị chi tiết đáp án
        private Visibility _answerDetailsVisibility = Visibility.Collapsed;
        public Visibility AnswerDetailsVisibility
        {
            get => _answerDetailsVisibility;
            set => SetProperty(ref _answerDetailsVisibility, value);
        }

        // Danh sách câu trả lời với giải thích AI
        public ObservableCollection<QuestionResultItem> QuestionResults { get; }

        // Trạng thái đang tải giải thích
        private bool _isLoadingExplanations;
        public bool IsLoadingExplanations
        {
            get => _isLoadingExplanations;
            set => SetProperty(ref _isLoadingExplanations, value);
        }

        // Tiến độ tải giải thích
        private string _loadingProgress = string.Empty;
        public string LoadingProgress
        {
            get => _loadingProgress;
            set => SetProperty(ref _loadingProgress, value);
        }

        #endregion

        #region Commands

        public ICommand LoadAiExplanationsCommand { get; }
        public ICommand CloseCommand { get; }

        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        public ExamResultViewModel(ExamResult examResult, bool showAnswers, IAiService aiService)
        {
            _examResult = examResult ?? throw new ArgumentNullException(nameof(examResult));
            _showAnswers = showAnswers;
            _aiService = aiService ?? throw new ArgumentNullException(nameof(aiService));

            QuestionResults = new ObservableCollection<QuestionResultItem>();

            // Initialize commands
            LoadAiExplanationsCommand = new AsyncRelayCommand(async _ => await LoadAiExplanationsAsync());
            CloseCommand = new RelayCommand(_ => CloseWindow());

            // Load dữ liệu
            LoadExamResult();
        }

        /// <summary>
        /// Load thông tin kết quả thi
        /// </summary>
        private void LoadExamResult()
        {
            // Thông tin cơ bản
            ExamName = _examResult.ExamName;
            Score = _examResult.Score;
            Grade = _examResult.Grade_Result;
            CorrectAnswers = _examResult.CorrectAnswers;
            WrongAnswers = _examResult.TotalQuestions - _examResult.CorrectAnswers;

            // Thời gian
            int minutes = _examResult.TimeSpent / 60;
            int seconds = _examResult.TimeSpent % 60;
            TimeSpent = $"{minutes:D2}:{seconds:D2}";

            // Màu xếp loại
            GradeBrush = Grade switch
            {
                "Xuất sắc" => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                "Giỏi" => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
                "Khá" => new SolidColorBrush(Color.FromRgb(255, 152, 0)),
                "Trung bình" => new SolidColorBrush(Color.FromRgb(255, 193, 7)),
                "Yếu" => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                _ => Brushes.Gray
            };

            // Load chi tiết đáp án nếu được phép
            if (_showAnswers)
            {
                AnswerDetailsVisibility = Visibility.Visible;
                LoadQuestionResults();
            }
        }

        /// <summary>
        /// Load danh sách câu hỏi và đáp án
        /// </summary>
        private void LoadQuestionResults()
        {
            QuestionResults.Clear();

            foreach (var answer in _examResult.Answers)
            {
                var item = new QuestionResultItem
                {
                    QuestionText = answer.QuestionText,
                    SelectedAnswer = string.IsNullOrEmpty(answer.SelectedAnswer) ? "(Không trả lời)" : answer.SelectedAnswer,
                    CorrectAnswer = answer.CorrectAnswer,
                    IsCorrect = answer.IsCorrect,
                    ResultText = answer.IsCorrect ? "✓ Đúng" : "✗ Sai",
                    ResultColor = answer.IsCorrect 
                        ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) 
                        : new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                    AiExplanation = string.Empty,
                    IsExplanationLoaded = false,
                    ShowAiButton = false,  // Ẩn nút AI ban đầu
                    IsLoadingSingle = false
                };

                QuestionResults.Add(item);
            }
        }

        /// <summary>
        /// Load giải thích AI cho tất cả câu hỏi
        /// </summary>
        private async Task LoadAiExplanationsAsync()
        {
            if (QuestionResults.Count == 0)
                return;

            IsLoadingExplanations = true;
            int total = QuestionResults.Count;
            int completed = 0;

            try
            {
                // Load giải thích cho từng câu hỏi
                foreach (var item in QuestionResults)
                {
                    if (!item.IsExplanationLoaded)
                    {
                        completed++;
                        LoadingProgress = $"Đang tải giải thích {completed}/{total}...";

                        try
                        {
                            // Gọi AI service
                            string explanation = await _aiService.GetExplanationAsync(
                                item.QuestionText,
                                item.CorrectAnswer,
                                item.SelectedAnswer
                            );

                            item.AiExplanation = explanation;
                            item.IsExplanationLoaded = true;
                        }
                        catch (Exception ex)
                        {
                            item.AiExplanation = $"❌ Lỗi khi tải giải thích: {ex.Message}";
                        }

                        // Delay nhỏ để tránh rate limit
                        await Task.Delay(500);
                    }
                }

                LoadingProgress = "✅ Đã tải xong tất cả giải thích!";
                await Task.Delay(2000);
                LoadingProgress = string.Empty;
            }
            catch (Exception ex)
            {
                LoadingProgress = $"❌ Lỗi: {ex.Message}";
            }
            finally
            {
                IsLoadingExplanations = false;
            }
        }

        /// <summary>
        /// Load giải thích AI cho một câu hỏi cụ thể
        /// </summary>
        public async Task LoadSingleQuestionExplanationAsync(QuestionResultItem item)
        {
            if (item == null || item.IsExplanationLoaded)
                return;

            item.IsLoadingSingle = true;
            item.ShowAiButton = false;

            try
            {
                // Gọi AI service
                string explanation = await _aiService.GetExplanationAsync(
                    item.QuestionText,
                    item.CorrectAnswer,
                    item.SelectedAnswer
                );

                item.AiExplanation = explanation;
                item.IsExplanationLoaded = true;
            }
            catch (Exception ex)
            {
                item.AiExplanation = $"❌ Lỗi khi tải giải thích: {ex.Message}";
            }
            finally
            {
                item.IsLoadingSingle = false;
            }
        }

        /// <summary>
        /// Đóng cửa sổ
        /// </summary>
        private void CloseWindow()
        {
            // Sẽ được handle bởi View
            Application.Current.Windows.OfType<Window>()
                .FirstOrDefault(w => w.DataContext == this)?.Close();
        }
    }

    /// <summary>
    /// Model cho một câu hỏi trong danh sách kết quả
    /// </summary>
    public class QuestionResultItem : ViewModelBase
    {
        private string _questionText = string.Empty;
        public string QuestionText
        {
            get => _questionText;
            set => SetProperty(ref _questionText, value);
        }

        private string _selectedAnswer = string.Empty;
        public string SelectedAnswer
        {
            get => _selectedAnswer;
            set => SetProperty(ref _selectedAnswer, value);
        }

        private string _correctAnswer = string.Empty;
        public string CorrectAnswer
        {
            get => _correctAnswer;
            set => SetProperty(ref _correctAnswer, value);
        }

        private bool _isCorrect;
        public bool IsCorrect
        {
            get => _isCorrect;
            set => SetProperty(ref _isCorrect, value);
        }

        private string _resultText = string.Empty;
        public string ResultText
        {
            get => _resultText;
            set => SetProperty(ref _resultText, value);
        }

        private Brush _resultColor = Brushes.Gray;
        public Brush ResultColor
        {
            get => _resultColor;
            set => SetProperty(ref _resultColor, value);
        }

        private string _aiExplanation = string.Empty;
        public string AiExplanation
        {
            get => _aiExplanation;
            set => SetProperty(ref _aiExplanation, value);
        }

        private bool _isExplanationLoaded;
        public bool IsExplanationLoaded
        {
            get => _isExplanationLoaded;
            set => SetProperty(ref _isExplanationLoaded, value);
        }

        private bool _isLoadingSingle;
        public bool IsLoadingSingle
        {
            get => _isLoadingSingle;
            set => SetProperty(ref _isLoadingSingle, value);
        }

        private bool _showAiButton;
        public bool ShowAiButton
        {
            get => _showAiButton;
            set => SetProperty(ref _showAiButton, value);
        }

        // Command để load giải thích cho câu này
        public ICommand? LoadSingleExplanationCommand { get; set; }
    }
}
