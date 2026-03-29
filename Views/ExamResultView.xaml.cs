using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using QuizzApp.ViewModels;

namespace QuizzApp.Views
{
    /// <summary>
    /// Code-behind cho ExamResultView
    /// View này sử dụng MVVM pattern với ExamResultViewModel
    /// </summary>
    public partial class ExamResultView : Window
    {
        public ExamResultView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Constructor nhận ViewModel từ bên ngoài
        /// </summary>
        public ExamResultView(ExamResultViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }

        /// <summary>
        /// Xử lý khi click vào câu hỏi - hiện nút AI
        /// </summary>
        private void QuestionItem_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is QuestionResultItem item)
            {
                // Toggle nút AI
                if (!item.IsExplanationLoaded)
                {
                    item.ShowAiButton = !item.ShowAiButton;
                }
            }
        }

        /// <summary>
        /// Xử lý khi click nút "Xem giải thích AI"
        /// </summary>
        private async void LoadAiForQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is QuestionResultItem item)
            {
                var viewModel = DataContext as ExamResultViewModel;
                if (viewModel != null)
                {
                    await viewModel.LoadSingleQuestionExplanationAsync(item);
                }
            }
        }
    }
}
