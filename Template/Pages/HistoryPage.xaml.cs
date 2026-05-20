using System;
using System.Linq;
using System.Windows.Controls;

namespace Template.Pages
{
    public partial class HistoryPage : Page
    {
        public HistoryPage()
        {
            InitializeComponent();

            var mainWindow = App.Current.MainWindow as MainWindow;
            mainWindow.ChangeTitle("История");

            // Временные справочники из Core.Context заменить на таблицы БД.
            EmployeeComboBox.ItemsSource = Core.Context.Employees.Prepend(new Employee { Id = 0, FullName = "Все сотрудники" }).ToList();
            AddressComboBox.ItemsSource = Core.Context.Addresses.Prepend(new Address { Id = 0, Name = "Все адреса" }).ToList();

            Filter(null, null);
        }

        public void Filter(object sender, EventArgs e)
        {
            if (HistoryListView == null)
            {
                return;
            }

            // Временный список истории заменить на запрос к таблице истории БД.
            var history = Core.Context.RequestHistories.ToList();

            // Типы Employee и Address заменить на классы, сгенерированные Entity Framework.
            var employee = EmployeeComboBox.SelectedItem as Employee;
            if (employee != null && employee.Id != 0)
            {
                history = history.Where(h => h.Employee == employee).ToList();
            }

            var address = AddressComboBox.SelectedItem as Address;
            if (address != null && address.Id != 0)
            {
                history = history.Where(h => h.Address == address).ToList();
            }

            HistoryListView.ItemsSource = history;
        }
    }
}
