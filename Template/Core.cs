using System;
using System.Collections.Generic;
using System.Linq;

namespace Template
{
    static internal class Core
    {
        // Временный контекст заменить на настоящий контекст Entity Framework.
        static private readonly DemoContext _context = new DemoContext();

        static public DemoContext Context
        {
            get
            {
                return _context;
            }
        }

        // Тип User заменить на класс пользователя, сгенерированный из БД.
        static public User CurrentUser { get; set; }
    }

    // Временный контекст ниже нужен только для работы шаблона без БД.
    // После подключения Entity Framework заменить на настоящий контекст БД и удалить DemoContext.
    public class DemoContext
    {
        public List<Role> Roles { get; } = new List<Role>();
        public List<User> Users { get; } = new List<User>();
        public List<Status> Statuses { get; } = new List<Status>();
        public List<Employee> Employees { get; } = new List<Employee>();
        public List<Address> Addresses { get; } = new List<Address>();
        public List<RequestItem> Requests { get; } = new List<RequestItem>();
        public List<RequestHistory> RequestHistories { get; } = new List<RequestHistory>();

        public DemoContext()
        {
            Roles.Add(new Role { Id = 1, Name = "Администратор" });
            Roles.Add(new Role { Id = 2, Name = "Сотрудник" });
            Roles.Add(new Role { Id = 3, Name = "Пользователь" });

            Users.Add(new User { Id = 1, Login = "admin", Password = "admin", FullName = "Администратор", RoleId = 1 });
            Users.Add(new User { Id = 2, Login = "worker", Password = "worker", FullName = "Сотрудник", RoleId = 2 });
            Users.Add(new User { Id = 3, Login = "user", Password = "user", FullName = "Пользователь", RoleId = 3 });

            Statuses.Add(new Status { Id = 1, Name = "Новая" });
            Statuses.Add(new Status { Id = 2, Name = "В работе" });
            Statuses.Add(new Status { Id = 3, Name = "Выполнена" });

            Employees.Add(new Employee { Id = 1, FullName = "Иванов И.И." });
            Employees.Add(new Employee { Id = 2, FullName = "Петров П.П." });

            Addresses.Add(new Address { Id = 1, Name = "ул. Центральная, д. 1" });
            Addresses.Add(new Address { Id = 2, Name = "ул. Лесная, д. 5" });

            Requests.Add(new RequestItem
            {
                Id = 1,
                Address = Addresses[0],
                ApplicantName = "Сидоров С.С.",
                Phone = "89990000000",
                Description = "Краткое описание заявки или основной сущности",
                Employee = Employees[0],
                Status = Statuses[0],
                CreatedAt = DateTime.Today
            });

            RequestHistories.Add(new RequestHistory
            {
                Id = 1,
                Request = Requests[0],
                Employee = Employees[0],
                Address = Addresses[0],
                Text = "Заявка создана",
                CreatedAt = DateTime.Today
            });
        }
        // Временные данные выше удалить вместе с DemoContext после подключения настоящей БД.

        public void SaveChanges()
        {
            // Здесь обычно вызывается Entity Framework: context.SaveChanges().
        }

        public int GetNextRequestId()
        {
            // В реальной БД Id обычно создается автоматически, этот метод удалить.
            return Requests.Count == 0 ? 1 : Requests.Max(r => r.Id) + 1;
        }
    }

    // Временные модели ниже удалить, если Entity Framework сгенерировал классы из БД.
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public int RoleId { get; set; }
    }

    public class Status
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
    }

    public class Address
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class RequestItem
    {
        public int Id { get; set; }
        public Address Address { get; set; }
        public string ApplicantName { get; set; }
        public string Phone { get; set; }
        public string Description { get; set; }
        public Employee Employee { get; set; }
        public Status Status { get; set; }
        public DateTime CreatedAt { get; set; }

        // Временное вычисляемое свойство оставить только если оно нужно после генерации EF-модели.
        public string Title
        {
            get
            {
                return string.Format("Заявка #{0} | {1}", Id, Address?.Name);
            }
        }
    }

    public class RequestHistory
    {
        public int Id { get; set; }
        public RequestItem Request { get; set; }
        public Employee Employee { get; set; }
        public Address Address { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
