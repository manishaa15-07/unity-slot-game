using System;

/// <summary>Player balance. Plain C#, so it is easy to test.</summary>
public class Wallet
{
    public int Balance { get; private set; }
    public event Action Changed;

    public Wallet(int start) => Balance = start;

    public bool TrySpend(int amount)
    {
        if (amount > Balance) return false;
        Balance -= amount;
        Changed?.Invoke();
        return true;
    }

    public void Add(int amount)
    {
        Balance += amount;
        Changed?.Invoke();
    }
}
