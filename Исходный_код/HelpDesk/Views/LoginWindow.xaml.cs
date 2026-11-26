using System.Windows;

namespace HelpDesk.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // ПР №8. Проверка пустых полей
            if (string.IsNullOrWhiteSpace(LoginTextBox.Text))
            {
                MessageBox.Show(
                    "Введите логин.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                LoginTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordInput.Password))
            {
                MessageBox.Show(
                    "Введите пароль.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                PasswordInput.Focus();
                return;
            }

            string login = LoginTextBox.Text.Trim();
            string password = PasswordInput.Password;

            // ПР №7. Временная авторизация.
            // В ПР №11 будет заменена проверкой через AuthService → ADO.NET → таблица Users.
            if (login == "admin" && password == "12345")
            {
                MainWindow mainWindow = new MainWindow(login);

                mainWindow.Show();

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Неверный логин или пароль.",
                    "Ошибка авторизации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
                PasswordInput.Clear();
                PasswordInput.Focus();
            }
        }
    }
}
