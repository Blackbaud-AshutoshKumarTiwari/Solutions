create table Customers(
CustomerId int primary key,
CustomerName Nvarchar(100)
)


create table Agents(
AgentId int primary key,
AgentName Nvarchar(100)
)



create table Tickets(
TicketId int primary key,
CustomerId int not null,
AgentId int Null,
Status varchar(20),
CreatedDate date,
constraint FK_Tickets_Customers 
Foreign key (CustomerId) references Customers(CustomerId),
constraint FK_Agents_Tickets
Foreign key (AgentId) references Agents(AgentId)
);

select * from Agents
Select * from Customers
select * from Tickets

insert into Customers (CustomerId,CustomerName)
values
(1,'Ashutosh'),
(2,'Dev'),
(3,'Bhagyalakhsmi')

insert into Agents(AgentId,AgentName) 
values 
(1,'Arun'),
(2,'raja')

insert into Tickets( TicketId,CustomerId,AgentId,Status,CreatedDate)
values 
(101, 1, 1,    'Closed',  '2026-01-05'),
(102, 1, 1,    'Open',    '2026-01-10'),
(103, 2, 2,    'Closed',  '2026-02-01'),
(104, 2, NULL, 'Open',    '2026-02-15'),  
(105, 3, 2,    'Pending', '2026-03-01'),
(106, 3, NULL, 'Open',    '2026-03-05');  


select * from Agents
Select * from Customers
select * from Tickets

CREATE TABLE Department (
    DepartmentID   INT PRIMARY KEY,
    DepartmentName VARCHAR(50)
)

CREATE TABLE Employee (
    EmployeeID   INT PRIMARY KEY,
    EmployeeName VARCHAR(100),
    DepartmentID INT,
    Salary       DECIMAL(10,2),
    DOB          DATE,
    CONSTRAINT FK_Employee_Department
    FOREIGN KEY (DepartmentID) REFERENCES Department(DepartmentID)
)

INSERT INTO Department (DepartmentID, DepartmentName) VALUES
(1, 'IT'),
(2, 'HR'),
(3, 'Admin');



;WITH Numbers AS (
    SELECT TOP 50 ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.objects
)
INSERT INTO Employee (EmployeeID, EmployeeName, DepartmentID, Salary, DOB)
SELECT
    n,
    CONCAT('IT_Employee_', n),
    1,
    40000 + (n * 500),                                 -
    DATEADD(YEAR, -22 - (n % 15), DATEADD(DAY, n, '2026-01-01'))  
FROM Numbers;
SELECT * FROM Employee


;WITH Numbers AS (
    SELECT TOP 20 ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.objects
)
INSERT INTO Employee (EmployeeID, EmployeeName, DepartmentID, Salary, DOB)
SELECT
    n + 50,
    CONCAT('HR_Employee_', n),
    2,
    35000 + (n * 400),
    DATEADD(YEAR, -25 - (n % 10), DATEADD(DAY, n, '2026-01-01'))
FROM Numbers;



;WITH Numbers AS (
    SELECT TOP 10 ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.objects
)
INSERT INTO Employee (EmployeeID, EmployeeName, DepartmentID, Salary, DOB)
SELECT
    n + 70,
    CONCAT('Admin_Employee_', n),
    3,
    30000 + (n * 300),
    DATEADD(YEAR, -28 - (n % 8), DATEADD(DAY, n, '2026-01-01'))
FROM Numbers;


CREATE TABLE Accounts (
    AccountID INT PRIMARY KEY,
    AccountHolder VARCHAR(100),
    Balance DECIMAL(10,2)
);

INSERT INTO Accounts (AccountID, AccountHolder, Balance) VALUES
(1, 'Rahul', 10000),
(2, 'Meena', 5000);
GO


-- 1. Employees earning more than 60,000

CREATE VIEW vw_HighEarners AS
SELECT EmployeeID, EmployeeName, Salary
FROM Employee
WHERE Salary > 60000;
GO


-- 2. Employee details with Department names
CREATE VIEW vw_EmployeeWithDepartment AS
SELECT
    e.EmployeeID,
    e.EmployeeName,
    e.Salary,
    e.DOB,
    d.DepartmentName
FROM Employee e
INNER JOIN Department d ON e.DepartmentID = d.DepartmentID;
GO


--  SCALAR FUNCTIONS
-- 1. Annual salary from monthly salary
CREATE FUNCTION dbo.fn_GetAnnualSalary (@MonthlySalary DECIMAL(10,2))
RETURNS DECIMAL(10,2)
AS
BEGIN
    RETURN @MonthlySalary * 12;
END;
GO

-- 2. Age from DOB

CREATE FUNCTION dbo.fn_GetAge (@DOB DATE)
RETURNS INT
AS
BEGIN
    RETURN DATEDIFF(YEAR, @DOB, GETDATE())
           - CASE
                WHEN (MONTH(@DOB) > MONTH(GETDATE()))
                     OR (MONTH(@DOB) = MONTH(GETDATE()) AND DAY(@DOB) > DAY(GETDATE()))
                THEN 1
                ELSE 0
             END;
END;
GO