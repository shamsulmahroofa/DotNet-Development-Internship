# Task 05 – ASP.NET Core Student Management API

## Project Overview

This project is part of the .NET Development Internship at Auspify Technologies.

The objective is to develop a RESTful Student Management API using ASP.NET Core Web API. The application provides endpoints to create, retrieve, update, and delete student records.

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 9
- Entity Framework Core
- SQLite Database
- Swagger / OpenAPI
- Swashbuckle.AspNetCore
- Visual Studio 2022

## Project Structure

```text
Task-05-ASP.NET-Core/
│
├── StudentManagementApi/
│   ├── Controllers/
│   │   └── StudentsController.cs
│   │
│   ├── Data/
│   │   └── StudentDbContext.cs
│   │
│   ├── Models/
│   │   └── Student.cs
│   │
│   ├── Properties/
│   ├── appsettings.json
│   ├── Program.cs
│   └── StudentManagementApi.csproj
│
├── Task05AspNetCore.sln
└── README.md
```

## Main Features

1. Create new student records.
2. Retrieve all registered students.
3. Retrieve an individual student using their ID.
4. Update existing student information.
5. Delete student records.
6. Store student information using SQLite.
7. Manage database operations using Entity Framework Core.
8. Explore and test API endpoints using Swagger UI.

## Student Information

Each student record contains:

- ID
- Student Number
- Full Name
- Email
- Degree Program
- Enrollment Date

## API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Students` | Retrieve all students |
| POST | `/api/Students` | Register a new student |
| GET | `/api/Students/{id}` | Retrieve a student by ID |
| PUT | `/api/Students/{id}` | Update student information |
| DELETE | `/api/Students/{id}` | Delete a student |

## Database Configuration

The application uses SQLite for data storage.

Database connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=students.db"
  }
}
```

Entity Framework Core is used to manage database operations and student records.

## Installation and Execution

### Prerequisites

- .NET 9 SDK
- Visual Studio 2022
- Git

### Step 1 – Clone the Repository

```bash
git clone https://github.com/shamsulmahroofa/DotNet-Development-Internship.git
```

### Step 2 – Navigate to the Project

```bash
cd DotNet-Development-Internship/Task-05-ASP.NET-Core
```

### Step 3 – Restore Dependencies

```bash
dotnet restore
```

### Step 4 – Build the Application

```bash
dotnet build
```

### Step 5 – Run the API

```bash
dotnet run --project StudentManagementApi/StudentManagementApi.csproj
```

### Step 6 – Open Swagger

Open the Swagger URL displayed in the terminal, followed by `/swagger`.

Example:

```text
http://localhost:5280/swagger
```

## Testing

The following operations were manually tested using Swagger UI:

- Student registration.
- Retrieving all student records.
- Retrieving an individual student by ID.
- Updating student information.
- Deleting student records.

The application was successfully built and the API endpoints were tested.

## Learning Outcomes

Through this project, I gained practical experience in:

- Developing RESTful APIs using ASP.NET Core.
- Implementing CRUD operations.
- Working with Entity Framework Core.
- Integrating SQLite databases.
- Configuring Swagger and OpenAPI documentation.
- Testing API endpoints using Swagger UI.

## Internship Information

**Program:** .NET Development Internship

**Task:** 05 – ASP.NET Core

**Project:** Student Management API

**Repository:** DotNet-Development-Internship

**GitHub:** https://github.com/shamsulmahroofa/DotNet-Development-Internship

---

*Developed as part of the .NET Development Internship.*