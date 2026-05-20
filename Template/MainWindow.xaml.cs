using System.Windows;
using System.Windows.Navigation;
using Template.Pages;

namespace Template
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new AuthPage());
            ChangeTitle("Авторизация");
        }

        private void GoBackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
        }

        public void ChangeUsername(string username)
        {
            UsernameTextBlock.Text = username;
        }

        public void ChangeTitle(string title)
        {
            PageTitleTextBlock.Text = title;
            Title = title;
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (MainFrame.Content is AuthPage)
            {
                ChangeTitle("Авторизация");
                ChangeUsername("");
            }
            else if (MainFrame.Content is RequestsPage)
            {
                ChangeTitle("Список заявок");
            }
            else if (MainFrame.Content is RequestAddEditPage requestAddEditPage)
            {
                ChangeTitle(requestAddEditPage.HeaderTitle);
            }
            else if (MainFrame.Content is HistoryPage)
            {
                ChangeTitle("История");
            }
        }
    }
}
