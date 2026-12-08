# Task 01 – Understanding .NET Framework & .NET Core

## Project: .NET Environment Explorer

**Internship:** .NET Development Internship  
**Level:** Level 1 – Basic  
**Task:** 01 – Understanding .NET Framework & .NET Core  
**Framework:** .NET 9.0  
**Language:** C#  

## 1. Project Overview

The .NET Environment Explorer is a C# console application developed to inspect and display information about the installed .NET runtime, operating system, system architecture, application environment and selected environment variables.

The application uses the Spectre.Console NuGet package to generate a formatted terminal interface with a structured information table.

## 2. Technologies Used

- C#
- .NET 9.0 SDK
- Visual Studio Community 2022
- Spectre.Console 0.57.2
- NuGet Package Manager
- Git and GitHub

## 3. Implemented Features

### .NET Information
- Framework description
- Runtime version
- Operating system description

### System Architecture
- Operating system architecture
- Process architecture
- 64-bit operating system verification
- 64-bit process verification

### Application Information
- Machine name
- Current Windows username
- Application base directory
- Current working directory

### Environment Variables
- DOTNET_ROOT
- DOTNET_VERSION
- ASPNETCORE_ENVIRONMENT

### Console Interface
- Formatted terminal heading
- Structured information table
- Coloured output
- Successful execution notification

## 4. NuGet Package Management

**Package:** Spectre.Console  
**Version:** 0.57.2  
**Source:** nuget.org

The package was installed through Visual Studio's NuGet Package Manager and integrated into the application.

It is used for formatted terminal output, Figlet text, coloured headings and structured tables.

## 5. Project Structure

```text
Task-01-Understanding-DotNet/
│
├── DotNetEnvironmentExplorer/
│   ├── DotNetEnvironmentExplorer.sln
│   ├── DotNetEnvironmentExplorer.csproj
│   └── Program.cs
│
├── Screenshots/
│
└── README.md
```

## 6. How to Run the Application

Open the solution in Visual Studio 2022.

Alternatively, use the .NET CLI:

```bash
dotnet restore
dotnet build
dotnet run --project DotNetEnvironmentExplorer/DotNetEnvironmentExplorer.csproj
```

## 7. Testing and Verification

The following checks were performed:

- NuGet package restoration completed successfully.
- Project compilation completed successfully.
- Application execution completed successfully.
- Runtime and operating system information displayed correctly.
- System architecture information verified.
- Selected environment variables inspected.
- Spectre.Console formatting tested successfully.

**Build Status:** Successful  
**Execution Status:** Successful

## 8. Learning Outcomes

Through this practical exercise, I gained experience in:

- Creating and configuring a C# console application.
- Working with the .NET SDK and runtime.
- Understanding project and solution configuration.
- Managing third-party dependencies using NuGet.
- Integrating external libraries into a C# application.
- Building, running and verifying .NET applications.
- Organizing source code using Git and GitHub.

## 9. Conclusion

The .NET Environment Explorer was successfully developed and tested using Visual Studio 2022 and .NET 9.0.

The project demonstrates practical experience with the .NET development environment, C# application development, NuGet dependency management and third-party library integration.