-- 1. Создание базы данных
CREATE DATABASE ProjectDb;
GO

USE ProjectDb;
GO

-- 2. Таблица сотрудников
CREATE TABLE Employees (
    Id          INT             NOT NULL IDENTITY(1,1) PRIMARY KEY,
    LastName    NVARCHAR(100)   NOT NULL,
    FirstName   NVARCHAR(100)   NOT NULL,
    MiddleName  NVARCHAR(100)   NULL,
    Email       NVARCHAR(255)   NOT NULL UNIQUE
);
GO

-- 3. Таблица проектов
CREATE TABLE Projects (
    Id                      INT             NOT NULL IDENTITY(1,1) PRIMARY KEY,
    Name                    NVARCHAR(500)   NOT NULL,
    StartDate               DATE            NOT NULL,
    EndDate                 DATE            NOT NULL,
    Priority                INT             NOT NULL,
    CustomerCompanyName     NVARCHAR(300)   NOT NULL,
    ContractorCompanyName   NVARCHAR(300)   NOT NULL,
    ManagerId               INT             NOT NULL,
    CONSTRAINT FK_Projects_Manager FOREIGN KEY (ManagerId) REFERENCES Employees(Id) ON DELETE NO ACTION
);
GO

-- 4. Таблица исполнителей проектов (M:N)
CREATE TABLE ProjectEmployees (
    ProjectId   INT NOT NULL,
    EmployeeId  INT NOT NULL,
    CONSTRAINT PK_ProjectEmployees PRIMARY KEY (ProjectId, EmployeeId),
    CONSTRAINT FK_ProjectEmployees_Project FOREIGN KEY (ProjectId) REFERENCES Projects(Id) ON DELETE CASCADE,
    CONSTRAINT FK_ProjectEmployees_Employee FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE
);
GO

-- 5. Таблица документов
CREATE TABLE Documents (
    Id          INT             NOT NULL IDENTITY(1,1) PRIMARY KEY,
    ProjectId   INT             NULL,                   -- может быть NULL для временных файлов
    FileName    NVARCHAR(500)   NOT NULL,
    FilePath    NVARCHAR(1000)  NOT NULL,
    UploadDate  DATETIME2       NOT NULL CONSTRAINT DF_Documents_UploadDate DEFAULT GETDATE(),
    CONSTRAINT FK_Documents_Project FOREIGN KEY (ProjectId) REFERENCES Projects(Id) ON DELETE CASCADE
);
GO