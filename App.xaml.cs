using System.Configuration;
using System.Data;
using System.Windows;

namespace QuizzApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Force update the generated question bank per latest spec
            QuestionBankGenerator.ForceRegenerate(backup: true);
        }
    }

}
