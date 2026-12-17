# Task 08 – Asynchronous Programming & Multithreading

## Overview
This project demonstrates asynchronous programming and multithreading concepts using C# and .NET 9.

## Technologies
- C#
- .NET 9
- Visual Studio 2022
- Task Parallel Library (TPL)

## Implemented Features

1. **Async/Await** – Executes asynchronous operations without blocking the calling thread.
2. **Task Parallel Library** – Executes multiple tasks concurrently.
3. **ThreadPool** – Executes background work using ThreadPool.
4. **BackgroundWorker** – Demonstrates background processing.
5. **Race Condition Prevention** – Uses lock to protect shared data.
6. **Deadlock Prevention** – Demonstrates consistent lock ordering.

## How to Run

```bash
dotnet restore
dotnet build
dotnet run
```

## Testing Results

All six demonstrations executed successfully.

- Asynchronous operation completed.
- Three parallel tasks completed.
- ThreadPool operation completed.
- BackgroundWorker operation completed.
- Shared counter reached 10,000.
- Deadlock prevention demonstrated.

## Learning Outcomes

- Understanding asynchronous programming.
- Executing concurrent tasks.
- Using background threads.
- Protecting shared resources.
- Understanding deadlock prevention.

## Author
Developed as part of the Codveda .NET Development Internship – Task 08.