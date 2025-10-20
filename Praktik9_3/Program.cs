using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik9_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount bankAccount = new BankAccount();
            bankAccount.Owner = "Елизавета";
            bankAccount.Balance = 231;
            int balance = bankAccount.Balance;

            bankAccount.Deposit(bankAccount.Owner, ref balance);
            bankAccount.Withdraf(bankAccount.Owner, ref balance);
        }
    }
}
