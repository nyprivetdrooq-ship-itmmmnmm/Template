using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Template.services;

namespace Template.Pages
{
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginTextBox.Text.Trim();
            var password = PasswordPasswordBox.Password;
            if (string.IsNullOrEmpty(login))
            {
                MessageHelper.ShowInfo("Введите логин.");
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageHelper.ShowInfo("Введите пароль.");
                return;
            }

            // Временный запрос к заглушке заменить на запрос к таблице Users из БД.
            var user = Core.Context.Users.FirstOrDefault(u => u.Login == login); 
            if (user == null || user.Password != password)
            {
                MessageHelper.ShowError("Пользователь не найден или пароль указан неверно.");
                return;
            }

            // Тип сохраненного пользователя заменить на класс пользователя из EF-модели.
            Core.CurrentUser = user;
            OpenMainPage(user.FullName);
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            // Гостевой вход оставить только если он требуется по заданию.
            Core.CurrentUser = null;
            OpenMainPage("Гость");
        }

        private void OpenMainPage(string username)
        {
            var mainWindow = App.Current.MainWindow as MainWindow;
            mainWindow.ChangeUsername(username);
            mainWindow.ChangeTitle("Список заявок");
            NavigationService.Navigate(new RequestsPage());
        }
    }
}
