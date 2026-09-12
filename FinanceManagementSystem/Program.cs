using System;

record Transaction(int Id, DateTime Date, decimal Amount, string Category);

interface ITransactionProcessor
{
    void Process(Transaction transaction);
}

class BankTransferProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"Bank Transfer: ${transaction.Amount} for {transaction.Category}");
    }
}

class MobileMoneyProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"Mobile Money: ${transaction.Amount} for {transaction.Category}");
    }
}

class CryptoWalletProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"Crypto Wallet: ${transaction.Amount} for {transaction.Category}");
    }
}

abstract class Account
{
    public string AccountNumber { get; }
    public decimal Balance { get; protected set; }

    protected Account(string accountNumber, decimal initialBalance)
    {
        AccountNumber = accountNumber;
        Balance = initialBalance;
    }

    public virtual void ApplyTransaction(Transaction transaction)
    {
        Balance -= transaction.Amount;
    }
}

sealed class SavingsAccount : Account
{
    public SavingsAccount(string accountNumber, decimal initialBalance) : base(accountNumber, initialBalance)
    {
    }

    public override void ApplyTransaction(Transaction transaction)
    {
        if (transaction.Amount > Balance)
        {
            Console.WriteLine("Insufficient funds");
            return;
        }
        Balance -= transaction.Amount;
        Console.WriteLine($"Updated balance: ${Balance}");
    }
}

class FinanceApp
{
    private readonly List<Transaction> _transactions = new();

    public void Run()
    {
        var account = new SavingsAccount("SAV-001", 1000m);

        var transaction1 = new Transaction(1, DateTime.Now, 150m, "Groceries");
        var transaction2 = new Transaction(2, DateTime.Now, 200m, "Utilities");
        var transaction3 = new Transaction(3, DateTime.Now, 75m, "Entertainment");

        var mobileMoneyProcessor = new MobileMoneyProcessor();
        var bankTransferProcessor = new BankTransferProcessor();
        var cryptoWalletProcessor = new CryptoWalletProcessor();

        mobileMoneyProcessor.Process(transaction1);
        account.ApplyTransaction(transaction1);
        _transactions.Add(transaction1);

        bankTransferProcessor.Process(transaction2);
        account.ApplyTransaction(transaction2);
        _transactions.Add(transaction2);

        cryptoWalletProcessor.Process(transaction3);
        account.ApplyTransaction(transaction3);
        _transactions.Add(transaction3);
    }
}

class Program
{
    static void Main()
    {
        var app = new FinanceApp();
        app.Run();
    }
}