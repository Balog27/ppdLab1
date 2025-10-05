using System.Threading;

public class Account
{
    public int Id { get; }
    private decimal _balance;
    private readonly object _lock = new object();

    public Account(int id, decimal initialBalance)
    {
        Id = id;
        _balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        lock (_lock)
        {
            _balance += amount;
        }
    }

    public bool Withdraw(decimal amount)
    {
        lock (_lock)
        {
            if (_balance >= amount)
            {
                _balance -= amount;
                return true;
            }
            return false;
        }
    }

    public decimal GetBalance()
    {
        lock (_lock)
        {
            return _balance;
        }
    }

    public object GetLock() => _lock;
}