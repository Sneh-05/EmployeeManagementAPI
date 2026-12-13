# Employee Management API

A RESTful Web API built using **ASP.NET Core and Entity Framework Core** to manage employee records. The application follows a service-based architecture and uses SQL Server for database operations.

## 🚀 Tech Stack

- **Backend:** C#, ASP.NET Core Web API
- **ORM:** Entity Framework Core
- **Database:** Microsoft SQL Server
- **API Documentation & Testing:** Swagger / OpenAPI
- **Database Migration:** EF Core Migrations
- **Version Control:** Git & GitHub

## ✨ Features

- Create new employee records.
- Retrieve all employees.
- Retrieve employee details by ID.
- Update existing employee information.
- Delete employee records.
- Perform database operations using Entity Framework Core.
- Maintain a structured and modular codebase using services and dependency injection.
- Manage database schema changes using EF Core Migrations.

## 📁 Project Structure

```text
EmployeeManagementAPI/
│
├── Controllers/
│   ├── EmployeesController.cs
│   └── WeatherForecastController.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Migrations/
│   ├── InitialCreate.cs
│   ├── InitialCreate.Designer.cs
│   └── AppDbContextModelSnapshot.cs
│
├── Models/
│   └── Employee.cs
│
├── Services/
│   ├── IEmployeeService.cs
│   └── EmployeeService.cs
│
├── Properties/
│   └── launchSettings.json
│
├── Program.cs
├── appsettings.json
├── EmployeeManagementAPI.csproj
├── EmployeeManagementAPI.http
└── README.md
```

## ⚙️ Getting Started

### Prerequisites

Make sure you have installed:

- .NET SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS) (optional)
- Visual Studio or Visual Studio Code

### 1. Clone the Repository

```bash
git clone https://github.com/Sneh-05/EmployeeManagementAPI.git
```

### 2. Navigate to the Project Directory

```bash
cd EmployeeManagementAPI
```

### 3. Configure the Database

Update the SQL Server connection string in `appsettings.json` according to your local database configuration.

### 4. Apply Database Migrations

```bash
dotnet ef database update
```

If the EF Core CLI is not installed:

```bash
dotnet tool install --global dotnet-ef
```

### 5. Run the Application

```bash
dotnet run
```

The API will start on the local development URL displayed in your terminal.

## 🔗 API Endpoints

Base route: `/api/employees`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/employees` | Get all employees |
| GET | `/api/employees/{id}` | Get employee by ID |
| POST | `/api/employees` | Add a new employee |
| PUT | `/api/employees/{id}` | Update employee details |
| DELETE | `/api/employees/{id}` | Delete an employee |

*Note: The endpoints above represent the intended CRUD functionality. Verify the controller implementation for exact request and response formats.*

## 🏗️ Architecture

The project follows a layered structure:

- **Controllers:** Handle incoming HTTP requests and return API responses.
- **Models:** Define the employee entity and its properties.
- **Data:** Contains the database context responsible for database communication.
- **Services:** Contains business logic and database operations.
- **Migrations:** Track and manage database schema changes.

## 🎯 Learning Objectives

This project was developed to gain practical experience in:

- ASP.NET Core Web API development.
- Entity Framework Core and database connectivity.
- Implementing CRUD operations.
- Dependency Injection and Service Layer architecture.
- SQL Server integration.
- RESTful API design and development.

## 👩‍💻 Author

**Sneha Sharma**

B.Tech Computer Science & Engineering

GitHub: [Sneh-05](https://github.com/Sneh-05)

---

⭐ If you find this project useful, feel free to explore the repository!
