using System;
using System.Threading;

public class BankTests
{
    private readonly Bank _bank;
    private readonly int _numThreads;
    private readonly int _operationsPerThread;
    private readonly decimal _initialTotal;

    public BankTests(int numAccounts, decimal initialBalance, int numThreads, int operationsPerThread)
    {
        _bank = new Bank(numAccounts, initialBalance);
        _numThreads = numThreads;
        _operationsPerThread = operationsPerThread;
        _initialTotal = numAccounts * initialBalance;
    }

    public void Run()
    {
        Thread[] threads = new Thread[_numThreads];
        for (int i = 0; i < _numThreads; i++)
        {
            threads[i] = new Thread(ThreadWork);
            threads[i].Start();
        }

        foreach (var t in threads)
            t.Join();

        // Final consistency check
        if (_bank.TotalBalance() != _initialTotal)
            Console.WriteLine("ERROR: Invariant violated! Total balance mismatch.");
        else
            Console.WriteLine("SUCCESS: Invariant holds. Total balance correct.");
    }

    private void ThreadWork()
    {
        var rand = new Random(Guid.NewGuid().GetHashCode());
        int n = _bank.AccountCount;
        for (int i = 0; i < _operationsPerThread; i++)
        {
            int from = rand.Next(n);
            int to;
            do { to = rand.Next(n); } while (to == from);
            decimal amount = (decimal)(rand.NextDouble() * 100);

            _bank.Transfer(from, to, amount);

        }
    }
}