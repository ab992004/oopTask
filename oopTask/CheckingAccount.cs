using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcountManagementSystem
{
    internal class CheckingAccount : Account
    {
        double fee = 1.5;
        public CheckingAccount(string name = "Unnamed Checking Account", double balance = 0.0): base(name, balance){}
        public override bool Withdraw(double amount)
        {
            return base.Withdraw(amount + fee);
        }
        
    }
}
