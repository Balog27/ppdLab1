using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Random random = new Random();
        int numAccounts = random.Next(10, 200);
        decimal initialBalance = random.Next(numAccounts + 1, 10000000);
        int numThreads = random.Next(4, 16);
        int operationsPerThread = random.Next(500, 5000);

        Console.WriteLine($"Number of Accounts: {numAccounts}");
        Console.WriteLine($"Initial Balance per Account: {initialBalance}");
        Console.WriteLine($"Number of Threads: {numThreads}");
        Console.WriteLine($"Operations per Thread: {operationsPerThread}");
        Console.WriteLine($"There were effectuated {numThreads * operationsPerThread} operations in total.");

        var test = new BankTests(numAccounts, initialBalance, numThreads, operationsPerThread);

        var sw = Stopwatch.StartNew();
        test.Run();
        sw.Stop();
        Console.WriteLine($"Elapsed time: {sw.ElapsedMilliseconds} ms");
    }
}