# Ticket Management System

## Overview

The Ticket Management System is a RESTful Web API built using ASP.NET Core and SQL Server.

The application allows users to create, manage, assign, search, update, and close support tickets. It follows a layered architecture with Controllers, Services, Repositories, DTOs, and Entity Framework Core for database access.

The project was developed as part of the Blackbaud Engineering Learning Program to demonstrate backend development, database design, API development, and SQL performance optimization.

---

## Features

### Ticket Management

- Create new tickets
- View all tickets
- View ticket by ID
- Update ticket details
- Assign tickets to users
- Close tickets
- Search tickets using filters

### Search Functionality

Search tickets by:

- Status
- Priority
- Category

### Stored Procedures

The application uses SQL Server stored procedures for:

- Creating tickets
- Searching tickets

### Database Optimization

- Non-clustered indexes
- Query optimization
- Execution plan analysis
- SQL Profiler review

---

## Technology Stack

### Backend

- ASP.NET Core Web API
- C#
- Entity Framework Core

### Database

- SQL Server
- Stored Procedures
- Views
- Functions
- Indexes

### Tools

- Visual Studio 2022
- SQL Server Management Studio (SSMS)
- Swagger
- Postman
- GitHub

---

## Architecture

The project follows a layered architecture:

```text
API Layer
    |
Service Layer
    |
Repository Layer
    |
SQL Server Database
```

### Controllers

Handle HTTP requests and responses.

### Services

Contain business logic and validation.

### Repositories

Manage data access and database operations.

### Database

Stores ticket information and executes stored procedures.

---

## API Endpoints

### Tickets

```http
POST   /api/Tickets
GET    /api/Tickets
GET    /api/Tickets/{id}
PUT    /api/Tickets/{id}
PATCH  /api/Tickets/{id}/assign
PATCH  /api/Tickets/{id}/close
POST   /api/Tickets/search
POST   /api/Tickets/sp
GET    /api/Tickets/sp
```

---

## Database Objects

### Stored Procedures

```sql
usp_CreateTicket
usp_SearchTickets
```

### Indexes

```sql
IX_Tickets_Status_Priority_CategoryId
IX_Tickets_CreatedDate
```

### Views

```sql
vw_HighEarners
vw_EmployeeWithDepartment
```

### Functions

```sql
fn_GetAnnualSalary
fn_GetAge
```

---

## Key Concepts Demonstrated

- REST API Development
- Dependency Injection
- Repository Pattern
- Entity Framework Core
- SQL Server
- Stored Procedures
- Transactions
- Error Handling
- DTOs
- Validation
- Pagination
- Filtering
- Sorting
- Swagger Documentation

---

## Learning Outcomes

This project demonstrates:

- Building scalable REST APIs
- Designing normalized databases
- Working with SQL Server stored procedures
- Implementing layered architecture
- Applying clean code principles
- Performance tuning using indexes and execution plans

---

## Author

**Ashutosh Kumar Tiwari**

Software Engineer Associate | Blackbaud
