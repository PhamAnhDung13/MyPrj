using System.Linq;
using System.Windows;

namespace QuizzApp
{
    public partial class ModernMessageBox : Window
    {
        public bool? Result { get; private set; }

        public ModernMessageBox(string title, string message, string primaryText = "OK", string? secondaryText = null)
        {
            InitializeComponent();
            TitleText.Text = title;
            MessageText.Text = message;
            PrimaryButton.Content = primaryText;

            if (!string.IsNullOrWhiteSpace(secondaryText))
            {
                SecondaryButton.Content = secondaryText;
                SecondaryButton.Visibility = Visibility.Visible;
            }
        }

        private void PrimaryButton_Click(object sender, RoutedEventArgs e)
        {
            Result = true;
            DialogResult = true;
            Close();
        }

        private void SecondaryButton_Click(object sender, RoutedEventArgs e)
        {
            Result = false;
            DialogResult = false;
            Close();
        }

        public static bool? ShowDialog(string title, string message, string primaryText = "OK", string? secondaryText = null, Window? owner = null)
        {
            var win = new ModernMessageBox(title, message, primaryText, secondaryText);
            owner ??= Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? Application.Current?.MainWindow;
            if (owner != null)
            {
                win.Owner = owner;
            }
            return win.ShowDialog();
        }
    }
}
