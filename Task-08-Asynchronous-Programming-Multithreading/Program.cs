
using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("==================================");
        Console.WriteLine(" ASYNC PROGRAMMING & MULTITHREADING");
        Console.WriteLine("==================================");

        // 1. Async and Await
        Console.WriteLine("\n1. ASYNC / AWAIT");

        await RunAsyncTask();

        // 2. Task Parallel Library
        Console.WriteLine("\n2. TASK PARALLEL LIBRARY (TPL)");

        Task task1 = Task.Run(() => DoWork("Task 1"));
        Task task2 = Task.Run(() => DoWork("Task 2"));
        Task task3 = Task.Run(() => DoWork("Task 3"));

        await Task.WhenAll(task1, task2, task3);

        // 3. ThreadPool
        Console.WriteLine("\n3. THREADPOOL");

        var completion = new TaskCompletionSource<string>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        ThreadPool.QueueUserWorkItem(_ =>
        {
            Thread.Sleep(1000);
            completion.SetResult("ThreadPool work completed!");
        });

        Console.WriteLine(await completion.Task);

        // 4. BackgroundWorker
        Console.WriteLine("\n4. BACKGROUND WORKER");

        using (var worker = new BackgroundWorker())
        {
            var result = new TaskCompletionSource<string>(
                TaskCreationOptions.RunContinuationsAsynchronously);

            worker.DoWork += (sender, e) =>
            {
                Thread.Sleep(1000);
                e.Result = "BackgroundWorker completed!";
            };

            worker.RunWorkerCompleted += (sender, e) =>
            {
                if (e.Error != null)
                    result.SetException(e.Error);
                else
                    result.SetResult(e.Result?.ToString() ?? "");
            };

            worker.RunWorkerAsync();

            Console.WriteLine(await result.Task);
        }

        // 5. Race Condition and Lock
        Console.WriteLine("\n5. RACE CONDITION PREVENTION");

        int counter = 0;
        object lockObject = new object();

        Parallel.For(0, 10000, i =>
        {
            lock (lockObject)
            {
                counter++;
            }
        });

        Console.WriteLine("Final counter value: " + counter);
        Console.WriteLine("Lock successfully protects shared data.");

        // 6. Deadlock Prevention
        Console.WriteLine("\n6. DEADLOCK PREVENTION");

        object firstLock = new object();
        object secondLock = new object();

        lock (firstLock)
        {
            lock (secondLock)
            {
                Console.WriteLine("Locks acquired in a consistent order.");
                Console.WriteLine("Deadlock prevention demonstrated.");
            }
        }

        Console.WriteLine("\n==================================");
        Console.WriteLine(" ALL TASKS COMPLETED SUCCESSFULLY");
        Console.WriteLine("==================================");
    }

    static async Task RunAsyncTask()
    {
        Console.WriteLine("Starting asynchronous operation...");

        await Task.Delay(1500);

        Console.WriteLine("Async operation completed!");
    }

    static void DoWork(string name)
    {
        Console.WriteLine(name + " is running.");
        Thread.Sleep(1000);
        Console.WriteLine(name + " completed.");
    }
}
