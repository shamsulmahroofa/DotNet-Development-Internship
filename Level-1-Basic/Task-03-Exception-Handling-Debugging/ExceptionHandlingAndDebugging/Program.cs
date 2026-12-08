
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("Logs/banking-log-.txt",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Banking application started.");

    BankAccount account = new BankAccount("ACC1001", 1000);

    bool running = true;

    while (running)
    {
        Console.Clear();
        Console.WriteLine("================================");
        Console.WriteLine("    BANKING TRANSACTION SYSTEM");
        Console.WriteLine("================================");
        Console.WriteLine("1. Check Balance");
        Console.WriteLine("2. Deposit Money");
        Console.WriteLine("3. Withdraw Money");
        Console.WriteLine("4. Exit");
        Console.Write("\nEnter your choice: ");

        string? choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    Console.WriteLine(
                        $"Current Balance: {account.Balance:C}");
                    Log.Information("Balance checked.");
                    break;

                case "2":
                    Console.Write("Enter deposit amount: ");

                    if (!decimal.TryParse(Console.ReadLine(),
                        out decimal deposit))
                        throw new ArgumentException(
                            "Invalid deposit amount.");

                    account.Deposit(deposit);
                    Console.WriteLine("Deposit successful!");
                    break;

                case "3":
                    Console.Write("Enter withdrawal amount: ");

                    if (!decimal.TryParse(Console.ReadLine(),
                        out decimal withdrawal))
                        throw new ArgumentException(
                            "Invalid withdrawal amount.");

                    account.Withdraw(withdrawal);
                    Console.WriteLine("Withdrawal successful!");
                    break;

                case "4":
                    running = false;
                    Log.Information("Application closed.");
                    Console.WriteLine("Thank you for banking with us.");
                    break;

                default:
                    Console.WriteLine("Invalid menu choice.");
                    Log.Warning("Invalid menu choice: {Choice}", choice);
                    break;
            }
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine($"Transaction Error: {ex.Message}");
            Log.Error(ex, "Insufficient balance exception.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Input Error: {ex.Message}");
            Log.Warning(ex, "Invalid transaction input.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
            Log.Error(ex, "Unexpected application error.");
        }

        if (running)
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}

public class BankAccount
{
    public string AccountNumber { get; }
    public decimal Balance { get; private set; }

    public BankAccount(string accountNumber, decimal initialBalance)
    {
        AccountNumber = accountNumber;

        if (initialBalance < 0)
            throw new ArgumentException(
                "Initial balance cannot be negative.");

        Balance = initialBalance;

        Log.Information("Account {AccountNumber} created.",
            AccountNumber);
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException(
                "Deposit amount must be greater than zero.");

        Balance += amount;

        Log.Information(
            "Deposited {Amount}. New balance: {Balance}",
            amount, Balance);
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException(
                "Withdrawal amount must be greater than zero.");

        if (amount > Balance)
            throw new InsufficientBalanceException(
                "Insufficient account balance.");

        Balance -= amount;

        Log.Information(
            "Withdrawn {Amount}. Remaining balance: {Balance}",
            amount, Balance);
    }
}

public class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message)
        : base(message)
    {
    }
}
