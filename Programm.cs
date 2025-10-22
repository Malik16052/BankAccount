namespace ConsoleApp1;

class Account
{
    static void Main()
    {
        BankAccount account1 = new("AZ123", "Malik", 345, 0829);

        account1.Deposit(200);

        account1.Withdraw(200,0829);

        account1.ChangePin(0829,082906);

        account1.DisplayInfo();



    }
}