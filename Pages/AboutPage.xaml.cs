using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NaskisApp.Pages
{
    public partial class AboutPage : Page
    {
        public AboutPage()
        {
            InitializeComponent();
        }

        private void GitHub_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://github.com/waneyok") { UseShellExecute = true });
        }
    }
}
