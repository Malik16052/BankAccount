namespace ConsoleApp1;

internal class BankAccount
{
    private string _accountNumber;
    private string _ownerName;
    private double _balance;
    private int _pin;


    private string AccountNumber { get; init; }
    private string OwnerName { get { return OwnerName; } set { OwnerName = value; } }
    private double Balance { get; }
    private int Pin { get;  }

    public BankAccount(string accountNumber, string ownerName, double balance, int pin)
    {
        _accountNumber = accountNumber;
        _ownerName = ownerName;
        if (balance > 0)
            Balance = balance;
        Pin = pin;

    }
    public void Deposit(double amount)
    {
        amount = _balance;
        if (amount > 0)
        {
            _balance += amount;
            Console.WriteLine($"Deposit successful\nBalance:{_balance}");
        }
        else Console.WriteLine("Invalid amount");

    }

    public void Withdraw(double amount, int pin)
    {   
         pin = _pin;
        amount = _balance;
        if (pin != _pin)
        {
            Console.WriteLine("Incorrect PIN");
        }
        if (amount > _balance)
        {
            Console.WriteLine("Insufficient balance");
        }
        if (pin == _pin && amount > _balance)
        {
            _balance -= amount;
            Console.WriteLine($"Withdrawal successful!\n Balance:{_balance}");
        }
    }

    public void ChangePin(int oldPin, int newPin)
    {
        if (oldPin != Pin)
        {
            Console.WriteLine("Incorrect old PIN");
        }
        if (newPin == Pin)
        {
            Console.WriteLine("New PIN cannot be the same");
        }
        if (oldPin == Pin && newPin != Pin)
        {
            newPin = int.Parse(Console.ReadLine());
        }
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Account holder’s name:{_ownerName}\nAccount number:{_accountNumber}\nBalance:{_balance}");
    }
}