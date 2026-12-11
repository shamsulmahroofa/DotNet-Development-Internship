# Task 07 – Microservices Architecture

## Overview

This project implements a containerized Microservices Architecture using .NET 9 and ASP.NET Core Web API.

The application is divided into independent services responsible for product management, order management, and order notifications. An API Gateway provides a centralized entry point for client requests, while RabbitMQ enables asynchronous communication between services.

Docker Compose is used to build, run, and manage the application containers.

## Technologies Used

- C#
- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- RabbitMQ
- YARP Reverse Proxy
- Docker
- Docker Compose
- RESTful APIs
- Visual Studio 2022
- Git and GitHub

## Architecture

The application consists of five main components:

### 1. ProductService

Manages product-related operations.

Features:
- Retrieve all products.
- Retrieve a product by ID.
- Create new products.
- Update existing products.
- Delete products.
- Store product information using SQLite and Entity Framework Core.

### 2. OrderService

Handles customer orders and communicates with ProductService.

Features:
- Retrieve all orders.
- Retrieve an order by ID.
- Create new orders.
- Validate product availability through ProductService.
- Check available stock before creating an order.
- Calculate order totals.
- Update and delete orders.
- Publish order-created events to RabbitMQ.

### 3. NotificationService

A background worker responsible for processing order-created events.

Features:
- Connect to RabbitMQ.
- Listen for `order.created` events.
- Consume messages asynchronously.
- Display order notification details, including customer information, product ID, quantity, and total amount.

### 4. API Gateway

Uses YARP (Yet Another Reverse Proxy) to provide centralized routing.

Gateway routes:

| Gateway Endpoint | Destination Service |
|---|---|
| `/products/{**catch-all}` | ProductService |
| `/orders/{**catch-all}` | OrderService |

The gateway forwards requests to the appropriate microservice and maps them to their respective API routes.

### 5. RabbitMQ

Provides asynchronous communication between OrderService and NotificationService.

When an order is successfully created, OrderService publishes an `order.created` event. NotificationService consumes the event and processes the notification independently.

## Project Structure

```text
Task-07-Microservices-Architecture/
│
├── ApiGateway/
│   ├── Properties/
│   ├── Dockerfile
│   ├── ApiGateway.csproj
│   ├── Program.cs
│   └── appsettings.json
│
├── ProductService/
│   ├── Controllers/
│   ├── Data/
│   ├── Migrations/
│   ├── Models/
│   ├── Properties/
│   ├── Dockerfile
│   ├── ProductService.csproj
│   └── Program.cs
│
├── OrderService/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Messaging/
│   ├── Migrations/
│   ├── Models/
│   ├── Properties/
│   ├── Dockerfile
│   ├── OrderService.csproj
│   └── Program.cs
│
├── NotificationService/
│   ├── Messaging/
│   ├── Properties/
│   ├── Dockerfile
│   ├── NotificationService.csproj
│   ├── Program.cs
│   └── Worker.cs
│
├── Task07Microservices.sln
└── docker-compose.yml
```

## API Endpoints

### ProductService

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/products` | Retrieve all products |
| GET | `/api/products/{id}` | Retrieve a product |
| POST | `/api/products` | Create a product |
| PUT | `/api/products/{id}` | Update a product |
| DELETE | `/api/products/{id}` | Delete a product |

### OrderService

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/orders` | Retrieve all orders |
| GET | `/api/orders/{id}` | Retrieve an order |
| POST | `/api/orders` | Create an order |
| PUT | `/api/orders/{id}` | Update an order |
| DELETE | `/api/orders/{id}` | Delete an order |

### API Gateway Endpoints

| Method | Gateway Endpoint | Description |
|---|---|---|
| GET | `/products` | Retrieve products through the gateway |
| POST | `/products` | Create a product through the gateway |
| GET | `/orders` | Retrieve orders through the gateway |
| POST | `/orders` | Create an order through the gateway |

The gateway also forwards requests containing resource IDs and additional route segments.

## Architecture Communication Flow

1. A client sends a request to the API Gateway.
2. The API Gateway routes the request to the appropriate microservice.
3. OrderService communicates with ProductService to validate the requested product and stock availability.
4. OrderService saves the order in its SQLite database.
5. OrderService publishes an order-created event to RabbitMQ.
6. NotificationService consumes the event.
7. The notification details are processed independently by the background worker.

## Installation and Execution

### Prerequisites

- .NET 9 SDK
- Docker Desktop
- Visual Studio 2022
- Git

### 1. Clone the Repository

```bash
git clone YOUR_REPOSITORY_URL
```

### 2. Navigate to Task 07

```bash
cd Task-07-Microservices-Architecture
```

### 3. Build the Solution

```bash
dotnet build Task07Microservices.sln
```

### 4. Validate Docker Compose Configuration

```bash
docker compose config --quiet
```

### 5. Start All Services

```bash
docker compose up -d --build
```

### 6. Check Container Status

```bash
docker compose ps
```

All five containers should be running, with RabbitMQ reporting a healthy status.

### 7. View Application Logs

```bash
docker compose logs -f
```

### 8. Stop the Application

```bash
docker compose down
```

## Application URLs

| Component | Local URL |
|---|---|
| API Gateway | http://localhost:5100 |
| ProductService | http://localhost:5101 |
| OrderService | http://localhost:5102 |
| RabbitMQ Management | http://localhost:15672 |

## Testing Results

The following operations were successfully tested during development:

- Successful .NET solution builds.
- Successful Docker image builds.
- Successful Docker Compose configuration validation.
- All five containers started successfully.
- RabbitMQ health check passed.
- Product retrieval through ProductService.
- Product retrieval through the API Gateway.
- Order retrieval through the API Gateway.
- Successful order creation through the API Gateway.
- Product validation through inter-service HTTP communication.
- Successful publishing of order-created events.
- Successful consumption of events by NotificationService.
- Order notification details displayed in NotificationService logs.

## Learning Outcomes

Through this project, practical experience was gained in:

- Designing microservices-based applications.
- Developing independent ASP.NET Core Web APIs.
- Implementing inter-service HTTP communication.
- Building centralized API routing with YARP.
- Implementing asynchronous messaging with RabbitMQ.
- Developing background workers.
- Integrating SQLite with Entity Framework Core.
- Containerizing .NET applications with Docker.
- Orchestrating multiple services using Docker Compose.
- Testing and troubleshooting distributed applications.

## Author

Developed as part of the .NET Development Internship – Task 07.

**Project Status: Completed**