# Task 02 – Student Management System

## Overview

A console-based Student Management System developed using C# and .NET 9.0 as part of the DotNet Development Internship.

The application demonstrates object-oriented programming principles and basic student record management operations.

## Features

- Register new students
- Prevent duplicate student IDs
- View all registered students
- Search students using Student ID
- Add student marks
- Calculate average marks
- Validate marks between 0 and 100
- Display student information

## Technologies Used

- C#
- .NET 9.0
- Visual Studio 2022
- Spectre.Console 0.57.2

## Project Structure

```text
Task-02-CSharp-Basics-OOP/
└── StudentManagementSystem/
    ├── Models/
    │   ├── Person.cs
    │   ├── Student.cs
    │   └── UndergraduateStudent.cs
    ├── Services/
    │   └── StudentService.cs
    ├── Program.cs
    └── StudentManagementSystem.csproj
```

## Object-Oriented Programming Concepts

- Abstraction
- Inheritance
- Encapsulation
- Polymorphism
- Method overriding
- Classes and objects

## How to Run

Navigate to the project directory:

```bash
cd StudentManagementSystem
```

Restore dependencies:

```bash
dotnet restore
```

Build the project:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

## Testing

The following operations were tested successfully:

- Student registration
- Student information display
- Student search
- Marks entry
- Average marks calculation
- Duplicate student ID validation

## Sample Test Data

| Field | Value |
|---|---|
| Student ID | ST001 |
| Name | Aathifa |
| Degree | BICT |
| Marks | 80, 90, 70 |
| Average | 80.00 |

## Notes

Student records are stored in application memory and are not persisted after the application closes.

## Internship Project

**Repository:** DotNet-Development-Internship

**Task:** 02 – C# Basics and Object-Oriented Programming

**Status:** Completed
