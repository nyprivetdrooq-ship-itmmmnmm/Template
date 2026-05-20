using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Template.services;

namespace Template.Pages
{
    public partial class RequestsPage : Page
    {
        public RequestsPage()
        {
            InitializeComponent();
            SetComboBoxItems();
            // Тип текущего пользователя и RoleId заменить на поля пользователя из EF-модели.
            SetInterfaceVisibility(Core.CurrentUser?.RoleId);
            Filter(null, null);
        }

        private void SetComboBoxItems()
        {
            // Временные справочники из Core.Context заменить на таблицы БД.
            StatusComboBox.ItemsSource = Core.Context.Statuses.Prepend(new Status { Id = 0, Name = "Все статусы" }).ToList();
            EmployeeComboBox.ItemsSource = Core.Context.Employees.Prepend(new Employee { Id = 0, FullName = "Все сотрудники" }).ToList();
        }

        private void SetInterfaceVisibility(int? roleId)
        {
            switch (roleId)
            {
                case null:
                    ManagementStackPanel.Visibility = Visibility.Collapsed;
                    break;
                case 3:
                    AddButton.Visibility = Visibility.Collapsed;
                    EditButton.Visibility = Visibility.Collapsed;
                    DeleteButton.Visibility = Visibility.Collapsed;
                    break;
                case 2:
                    DeleteButton.Visibility = Visibility.Collapsed;
                    break;
                case 1:
                    break;
            }
        }

        public void Filter(object sender, EventArgs e)
        {
            if (RequestsListView == null)
            {
                return;
            }

            // Временный список заявок заменить на запрос к основной таблице БД.
            var requests = Core.Context.Requests.ToList();
            var searchText = SearchTextBox.Text.Trim().ToLower();

            if (!string.IsNullOrEmpty(searchText))
            {
                requests = requests.Where(r =>
                    r.ApplicantName.ToLower().Contains(searchText) ||
                    r.Description.ToLower().Contains(searchText) ||
                    r.Address.Name.ToLower().Contains(searchText)).ToList();
            }

            // Типы Status и Employee заменить на классы, сгенерированные Entity Framework.
            var status = StatusComboBox.SelectedItem as Status;
            if (status != null && status.Id != 0)
            {
                requests = requests.Where(r => r.Status == status).ToList();
            }

            var employee = EmployeeComboBox.SelectedItem as Employee;
            if (employee != null && employee.Id != 0)
            {
                requests = requests.Where(r => r.Employee == employee).ToList();
            }

            RequestsListView.ItemsSource = requests;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RequestAddEditPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditPage();
        }

        private void RequestsListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OpenEditPage();
        }

        private void OpenEditPage()
        {
            // Тип RequestItem заменить на класс основной сущности из БД.
            var request = RequestsListView.SelectedItem as RequestItem;
            if (request == null)
            {
                MessageHelper.ShowInfo("Выберите запись.");
                return;
            }

            NavigationService.Navigate(new RequestAddEditPage(request));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            // Тип RequestItem заменить на класс основной сущности из БД.
            var request = RequestsListView.SelectedItem as RequestItem;
            if (request == null)
            {
                MessageHelper.ShowInfo("Выберите запись для удаления.");
                return;
            }

            if (!MessageHelper.ShowQuestion("Удалить выбранную запись?"))
            {
                return;
            }

            try
            {
                // Временное удаление из списка заменить на удаление записи через Entity Framework.
                Core.Context.Requests.Remove(request);
                Core.Context.SaveChanges();
                MessageHelper.ShowInfo("Запись удалена.");
                Filter(null, null);
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Не удалось удалить запись.\n\n" + ex.Message);
            }
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HistoryPage());
        }
    }
}
