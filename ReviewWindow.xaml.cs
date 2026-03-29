using System.Collections.Generic;
using System.Windows;

namespace QuizzApp
{
    public partial class ReviewWindow : Window
    {
        private readonly List<Question> _questions;

        public ReviewWindow(List<Question> questions)
        {
            InitializeComponent();
            _questions = questions ?? new List<Question>();
            lstQuestions.ItemsSource = _questions;
        }

        private void lstQuestions_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (lstQuestions.SelectedItem is Question selected)
            {
                txtQuestionDetail.Text = selected.Text;

                lstOptions.Items.Clear();
                for (int i = 0; i < selected.Options.Count; i++)
                {
                    // Use CorrectAnswers (a list of indices) instead of CorrectIndex
                    string prefix = (selected.CorrectAnswers != null && selected.CorrectAnswers.Contains(i)) ? "✔ " : "• ";
                    lstOptions.Items.Add($"{prefix}{selected.Options[i]}");
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
