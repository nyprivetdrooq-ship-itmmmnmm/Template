using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Template.services;

namespace Template.Pages
{
    public partial class RequestAddEditPage : Page
    {
        // Временный тип RequestItem заменить на класс основной сущности из БД.
        private readonly RequestItem _request = new RequestItem();
        public string HeaderTitle { get; private set; }

        public RequestAddEditPage(RequestItem request)
        {
            InitializeComponent();
            SetComboBoxes();
            HeaderTitle = request == null ? "Добавление записи" : "Редактирование записи";

            if (request != null)
            {
                _request = request;
                AddressComboBox.SelectedItem = request.Address;
                ApplicantNameTextBox.Text = request.ApplicantName;
                PhoneTextBox.Text = request.Phone;
                DescriptionTextBox.Text = request.Description;
                EmployeeComboBox.SelectedItem = request.Employee;
                StatusComboBox.SelectedItem = request.Status;
            }
        }

        private void SetComboBoxes()
        {
            // Временные справочники из Core.Context заменить на таблицы БД.
            AddressComboBox.ItemsSource = Core.Context.Addresses;
            EmployeeComboBox.ItemsSource = Core.Context.Employees;
            StatusComboBox.ItemsSource = Core.Context.Statuses;
        }

        private StringBuilder GetValidate()
        {
            var errMsg = new StringBuilder();

            if (AddressComboBox.SelectedItem == null) errMsg.AppendLine("Выберите адрес.");
            if (string.IsNullOrEmpty(ApplicantNameTextBox.Text.Trim())) errMsg.AppendLine("Введите ФИО заявителя или название.");
            if (string.IsNullOrEmpty(PhoneTextBox.Text.Trim())) errMsg.AppendLine("Введите телефон или контакт.");
            if (string.IsNullOrEmpty(DescriptionTextBox.Text.Trim())) errMsg.AppendLine("Введите описание.");
            if (EmployeeComboBox.SelectedItem == null) errMsg.AppendLine("Выберите исполнителя.");
            if (StatusComboBox.SelectedItem == null) errMsg.AppendLine("Выберите статус.");

            return errMsg;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var errMsg = GetValidate();
                if (errMsg.Length > 0)
                {
                    MessageHelper.ShowError(errMsg.ToString());
                    return;
                }

                // Временные типы Address, Employee, Status заменить на классы из EF-модели.
                _request.Address = AddressComboBox.SelectedItem as Address;
                _request.ApplicantName = ApplicantNameTextBox.Text.Trim();
                _request.Phone = PhoneTextBox.Text.Trim();
                _request.Description = DescriptionTextBox.Text.Trim();
                _request.Employee = EmployeeComboBox.SelectedItem as Employee;
                _request.Status = StatusComboBox.SelectedItem as Status;

                if (_request.Id == 0)
                {
                    // В реальной БД Id не назначать вручную, его создаст база.
                    _request.Id = Core.Context.GetNextRequestId();
                    _request.CreatedAt = DateTime.Today;
                    Core.Context.Requests.Add(_request);
                }

                // Временную запись истории заменить на добавление записи в таблицу истории БД.
                Core.Context.RequestHistories.Add(new RequestHistory
                {
                    Id = Core.Context.RequestHistories.Count + 1,
                    Request = _request,
                    Address = _request.Address,
                    Employee = _request.Employee,
                    Text = "Запись сохранена",
                    CreatedAt = DateTime.Now
                });

                // Временный SaveChanges заменить на сохранение через настоящий контекст Entity Framework.
                Core.Context.SaveChanges();
                MessageHelper.ShowInfo("Данные сохранены.");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Не удалось сохранить данные.\n\n" + ex.Message);
            }
        }
    }
}
