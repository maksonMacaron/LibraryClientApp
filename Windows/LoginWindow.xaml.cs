using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace LibraryClient
{
    public partial class LoginWindow : Window
    {
        /*
         * false — выбран режим регистрации;
         * true — выбран режим авторизации.
         */
        private bool _isLoginMode;

        /*
         * Временное локальное хранилище пользователей.
         * В следующих работах оно будет заменено запросами к серверу.
         */
        private static readonly List<UserAccount> Users = new()
        {
            new UserAccount
            {
                Login = "librarian",
                Password = "1234",
                Role = "Библиотекарь"
            }
        };

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void bLoginMode_Click(object sender, RoutedEventArgs e)
        {
            _isLoginMode = true;

            TitleTextBlock.Text = "Авторизация";
            DescriptionTextBlock.Text = "Введите данные учётной записи";
            bEnter.Content = "Войти";

            tbLogin.IsEnabled = true;
            pbPassword.IsEnabled = true;

            pbRepeatPassword.IsEnabled = false;
            pbRepeatPassword.Clear();

            RepeatPasswordLabel.Visibility = Visibility.Collapsed;
            pbRepeatPassword.Visibility = Visibility.Collapsed;

            bEnter.IsEnabled = true;
            StatusTextBlock.Text = string.Empty;

            tbLogin.Focus();
        }

        private void bRegistrationMode_Click(object sender, RoutedEventArgs e)
        {
            _isLoginMode = false;

            TitleTextBlock.Text = "Регистрация";
            DescriptionTextBlock.Text =
                "Создание локальной учётной записи библиотекаря";

            bEnter.Content = "Зарегистрироваться";

            tbLogin.IsEnabled = true;
            pbPassword.IsEnabled = true;
            pbRepeatPassword.IsEnabled = true;

            RepeatPasswordLabel.Visibility = Visibility.Visible;
            pbRepeatPassword.Visibility = Visibility.Visible;

            bEnter.IsEnabled = true;
            StatusTextBlock.Text = string.Empty;

            tbLogin.Focus();
        }

        private void bEnter_Click(object sender, RoutedEventArgs e)
        {
            StatusTextBlock.Text = string.Empty;

            if (_isLoginMode)
            {
                Login(tbLogin.Text, pbPassword.Password);
            }
            else
            {
                Register(
                    tbLogin.Text,
                    pbPassword.Password,
                    pbRepeatPassword.Password);
            }
        }

        private void Register(
            string login,
            string password,
            string repeatedPassword)
        {
            login = login.Trim();

            if (string.IsNullOrWhiteSpace(login))
            {
                ShowError("Введите логин.");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите пароль.");
                return;
            }

            if (password.Length < 4)
            {
                ShowError("Пароль должен содержать не менее четырёх символов.");
                return;
            }

            if (password != repeatedPassword)
            {
                ShowError("Введённые пароли не совпадают.");
                return;
            }

            bool loginAlreadyExists = Users.Any(user =>
                string.Equals(
                    user.Login,
                    login,
                    StringComparison.OrdinalIgnoreCase));

            if (loginAlreadyExists)
            {
                ShowError("Пользователь с таким логином уже существует.");
                return;
            }

            var newUser = new UserAccount
            {
                Login = login,
                Password = password,
                Role = "Библиотекарь"
            };

            Users.Add(newUser);

            MessageBox.Show(
                "Регистрация выполнена успешно.",
                "Информационная система библиотеки",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            OpenMainWindow(newUser);
        }

        private void Login(string login, string password)
        {
            login = login.Trim();

            if (string.IsNullOrWhiteSpace(login))
            {
                ShowError("Введите логин.");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите пароль.");
                return;
            }

            UserAccount? user = Users.FirstOrDefault(item =>
                string.Equals(
                    item.Login,
                    login,
                    StringComparison.OrdinalIgnoreCase)
                && item.Password == password);

            if (user == null)
            {
                ShowError("Неверный логин или пароль.");
                return;
            }

            OpenMainWindow(user);
        }

        private void OpenMainWindow(UserAccount user)
        {
            var mainWindow = new MainWindow(user.Login, user.Role);
            mainWindow.Show();

            Close();
        }

        private void ShowError(string message)
        {
            StatusTextBlock.Text = message;
        }
    }
}