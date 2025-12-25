using ResiBlood;
using System.Windows;

namespace ResiBlood
{
    public partial class WelcomeWindow : Window
    {
        public WelcomeWindow(string patientName)
        {
            InitializeComponent();
            txtWelcome.Text = $"Здравствуйте, {patientName}!";
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}