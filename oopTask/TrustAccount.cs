using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcountManagementSystem
{
    internal class TrustAccount: SavingAcount
    {
        public TrustAccount(string name = "Unnamed Trust Account", double balance = 0.0, double intsRate = 0) : base(name, balance, intsRate) { }
        private int cnt = 0;
        public override bool Deposit(double amount)
        {
            if(amount < 5000)
            {
            return base.Deposit(amount);
            }
            return base.Deposit(amount + 50);
        }
        public override bool Withdraw(double amount)
        {
            if(cnt >= 3 || amount > (balance * 0.2))
            {
                return false;
            }
            else
            {
                cnt++;
                return base.Withdraw(amount);
            }
        }
    }
}
