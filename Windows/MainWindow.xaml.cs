using System.Windows;

namespace LibraryClient
{
    public partial class MainWindow : Window
    {
        public MainWindow(string login, string role)
        {
            InitializeComponent();

            CurrentUserTextBlock.Text = login;
            CurrentRoleTextBlock.Text = role;
        }

        private void LogoutButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();

            Close();
        }
    }
}