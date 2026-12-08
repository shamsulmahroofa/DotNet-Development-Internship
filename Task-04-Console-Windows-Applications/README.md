# Task 04 – Console and Windows Applications

## Overview

This task demonstrates the development of Console and Windows Forms applications using C# and .NET 9.

## Applications

### 1. Console Application
- Student grade calculation.
- User input handling.
- Calculation and result display.
- Input validation and error handling.

### 2. Windows Forms Application
- Graphical user interface using Windows Forms.
- Student Grade Management System.
- User input through form controls.
- Grade and average calculation.
- Displaying calculated results.

## Technologies Used
- C#
- .NET 9
- Windows Forms
- Visual Studio 2022

## Project Structure

```text
Task-04-Console-Windows-Applications/
│
├── ConsoleApp/
│   ├── Program.cs
│   └── ConsoleApp.csproj
│
├── WindowsFormsApp/
│   ├── Form1.cs
│   ├── Form1.Designer.cs
│   ├── Program.cs
│   └── WindowsFormsApp.csproj
│
├── ConsoleAndWindowsApplications.sln
└── README.md
```

## Build Instructions

```bash
dotnet build ConsoleAndWindowsApplications.sln
```

## Run Applications

Console Application:

```bash
dotnet run --project ConsoleApp/ConsoleApp.csproj
```

Windows Forms Application:

```bash
dotnet run --project WindowsFormsApp/WindowsFormsApp.csproj
```

## Status

Completed – Both applications built and tested successfully.