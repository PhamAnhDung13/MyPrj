using System.Windows;
using System.Collections.Generic;


namespace QuizzApp
{
    public partial class ResultDetail : Window
    {
        public ResultDetail(int correct, int total, List<AnswerResult> results)
        {
            InitializeComponent();

            // Gán data cho DataGrid
            dgResults.ItemsSource = results;

            // Chỉ cho phép xem, không cho phép chỉnh sửa
            dgResults.IsReadOnly = true;
            dgResults.CanUserAddRows = false;
            dgResults.CanUserDeleteRows = false;
            dgResults.BeginningEdit += (s, e) => { e.Cancel = true; };
            dgResults.PreviewMouseDoubleClick += (s, e) => { e.Handled = true; };
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
