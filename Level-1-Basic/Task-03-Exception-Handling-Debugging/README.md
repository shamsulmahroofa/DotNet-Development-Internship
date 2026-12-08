# Task 03 – Exception Handling and Debugging

## Project: Banking Transaction Management System

### Overview
A C# console-based banking application developed to demonstrate exception handling, debugging techniques, input validation and structured logging.

### Technologies
- C#
- .NET 9
- Visual Studio 2022
- Serilog
- NuGet

### NuGet Packages
- Serilog
- Serilog.Sinks.Console
- Serilog.Sinks.File

### Features
1. Check account balance.
2. Deposit money.
3. Withdraw money.
4. Validate transaction inputs.
5. Handle insufficient balance exceptions.
6. Handle invalid input and unexpected errors.
7. Record application activities using Serilog.
8. Save logs to daily log files.

### Exception Handling
- try-catch-finally
- Custom InsufficientBalanceException
- ArgumentException
- General exception handling

### Testing Results

| Test | Scenario | Result |
|---|---|---|
| 1 | Check account balance | Passed |
| 2 | Deposit money | Passed |
| 3 | Withdraw money | Passed |
| 4 | Insufficient balance | Passed |
| 5 | Negative deposit amount | Passed |
| 6 | Invalid menu choice | Passed |
| 7 | Exit application | Passed |

### How to Run

1. Open the solution in Visual Studio 2022.
2. Restore NuGet packages.
3. Build the solution.
4. Run using Ctrl + F5.

### Logging
Serilog writes application events to the console and daily log files inside the Logs directory.

### Learning Outcomes
- Implementing exception handling in C#.
- Creating custom exceptions.
- Validating user input.
- Debugging .NET applications.
- Implementing structured logging.
- Managing NuGet dependencies.

**Status: Completed**
