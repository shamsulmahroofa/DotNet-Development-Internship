# Task 09 – Cloud Integration with Microsoft Azure

## Overview

This project demonstrates cloud integration using .NET 9 and Microsoft Azure technologies.

It includes an ASP.NET Core Web API integrated with Azure Blob Storage, an Azure Functions application, and an Azure DevOps CI/CD pipeline.

Azurite was used for local Azure Blob Storage development and testing without requiring an active Azure subscription.

## Technologies Used

- C#
- .NET 9
- ASP.NET Core Web API
- Azure Blob Storage
- Azure Storage SDK
- Azure Functions (Isolated Worker)
- Azurite
- Docker
- Azure DevOps Pipelines
- Visual Studio 2022

## Project Structure

```text
Task-09-Cloud-Integration-Azure/
│
├── Task09AzureFunction/
│   ├── HelloFunction.cs
│   ├── Program.cs
│   ├── host.json
│   └── Task09AzureFunction.csproj
│
├── Properties/
├── Program.cs
├── appsettings.json
├── azure-pipelines.yml
├── .gitignore
├── README.md
└── Task09AzureCloudIntegration.csproj
```

## Implemented Features

### 1. Azure Blob Storage Integration

- Upload files to Azure Blob Storage.
- List stored files.
- Download files using their file names.
- Automatically create storage containers.
- Generate unique file names.

### 2. Azure Functions

Implemented an HTTP-triggered function named `HelloFunction`.

- Accepts HTTP GET requests.
- Returns a successful HTTP response.
- Logs function execution information.

### 3. Local Cloud Storage Testing

Used Azurite through Docker to simulate Azure Blob Storage locally.

### 4. CI/CD Pipeline

Created an Azure DevOps pipeline (`azure-pipelines.yml`) to:

- Install the .NET 9 SDK.
- Restore project dependencies.
- Build the Web API.
- Build the Azure Functions application.
- Publish both applications.
- Upload build artifacts.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/files` | Upload a file |
| GET | `/files` | List stored files |
| GET | `/files/{fileName}` | Download a file |

## Testing Results

The following tests were completed successfully:

- Web API build.
- Azure Functions build.
- Local Azurite connection.
- File upload.
- File listing.
- File download.
- Downloaded file content verification.

## Build Commands

Build the Web API:

```bash
dotnet build Task09AzureCloudIntegration.csproj
```

Build Azure Functions:

```bash
dotnet build Task09AzureFunction/Task09AzureFunction.csproj
```

## Security Considerations

- Keep storage connection strings secure.
- Never commit passwords or credentials to GitHub.
- Use secure configuration for production deployments.
- Use Azurite for local development and testing.

## Deployment Status

Both applications were built and tested locally.

Actual Azure deployment was not performed because an active Azure subscription was unavailable.

The Azure DevOps pipeline configuration was prepared for CI/CD.

## Author

Developed as part of the DotNet Development Internship – Task 09.