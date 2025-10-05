using System;
using System.Collections.Generic;

public class Bank
{
    private readonly List<Account> _accounts;

    public Bank(int numAccounts, decimal initialBalance)
    {
        _accounts = new List<Account>();
        for (int i = 0; i < numAccounts; i++)
            _accounts.Add(new Account(i, initialBalance));
    }

    public int AccountCount => _accounts.Count;

    public bool Transfer(int fromId, int toId, decimal amount)
    {
        if (fromId == toId) return false;

        Account first, second;
        if (fromId < toId)
        {
            first = _accounts[fromId];
            second = _accounts[toId];
        }
        else
        {
            first = _accounts[toId];
            second = _accounts[fromId];
        }

        // Lock both accounts in a consistent order to avoid deadlocks
        lock (first.GetLock())
        {
            lock (second.GetLock())
            {
                if (_accounts[fromId].Withdraw(amount))
                {
                    _accounts[toId].Deposit(amount);
                    return true;
                }
                return false;
            }
        }
    }

    public decimal TotalBalance()
    {
        decimal total = 0;
        foreach (var acc in _accounts)
        {
            // Lock each account to read balance
            lock (acc.GetLock())
            {
                total += acc.GetBalance();
            }
        }
        return total;
    }

    public decimal TotalBalanceWithGlobalLock()
    {
        // Lock all accounts in order to prevent concurrent transfers
        var locks = new List<object>();
        foreach (var acc in _accounts)
            locks.Add(acc.GetLock());

        // Lock all in order
        locks.Sort((a, b) => ((Account)a).Id.CompareTo(((Account)b).Id));
        foreach (var l in locks)
            System.Threading.Monitor.Enter(l);
        try
        {
            decimal total = 0;
            foreach (var acc in _accounts)
                total += acc.GetBalance();
            return total;
        }
        finally
        {
            // Release in reverse order
            for (int i = locks.Count - 1; i >= 0; i--)
                System.Threading.Monitor.Exit(locks[i]);
        }
    }

    public Account GetAccount(int id) => _accounts[id];
}