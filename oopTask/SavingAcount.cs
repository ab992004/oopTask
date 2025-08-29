using System;

public class SavingAcount:Account
{
    public SavingAcount(string name = "Unnamed Saving Account", double balance = 0.0, double intsRate = 0) : base(name, balance)
    {
        IntsRate = intsRate;
    }
    public double IntsRate { get; set; }
public override bool Withdraw(double amount)
{
    return base.Withdraw(amount);
}
    public override bool Deposit(double amount)
    {
        return base.Deposit(amount + (amount * IntsRate));
    }
}
