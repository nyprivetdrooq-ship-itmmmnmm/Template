-- Шаблонный SQL-скрипт: адаптировать под тему задания или заменить скриптом реальной БД.

CREATE TABLE Roles (
    Id INT PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    RoleId INT NOT NULL REFERENCES Roles(Id)
);

CREATE TABLE Statuses (
    Id INT PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

CREATE TABLE Employees (
    Id INT PRIMARY KEY IDENTITY,
    FullName NVARCHAR(150) NOT NULL
);

CREATE TABLE Addresses (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(250) NOT NULL
);

CREATE TABLE Requests (
    Id INT PRIMARY KEY IDENTITY,
    AddressId INT NOT NULL REFERENCES Addresses(Id),
    ApplicantName NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(30) NOT NULL,
    Description NVARCHAR(1000) NOT NULL,
    EmployeeId INT NOT NULL REFERENCES Employees(Id),
    StatusId INT NOT NULL REFERENCES Statuses(Id),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE RequestHistories (
    Id INT PRIMARY KEY IDENTITY,
    RequestId INT NOT NULL REFERENCES Requests(Id),
    EmployeeId INT NOT NULL REFERENCES Employees(Id),
    AddressId INT NOT NULL REFERENCES Addresses(Id),
    Text NVARCHAR(500) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

INSERT INTO Roles (Id, Name) VALUES (1, N'Администратор'), (2, N'Сотрудник'), (3, N'Пользователь');
INSERT INTO Statuses (Id, Name) VALUES (1, N'Новая'), (2, N'В работе'), (3, N'Выполнена');
