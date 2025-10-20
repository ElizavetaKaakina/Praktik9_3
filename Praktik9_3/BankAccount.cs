using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik9_3
{
    internal class BankAccount
    {
        private string owner;
        private int balance;

        public string Owner
        {
            get { return owner; }
            set
            {
                if (!String.IsNullOrEmpty(value))
                {
                    owner = value;
                }
                else
                {
                    Console.WriteLine("Ошибка: строка пустая или null.");
                }
            }
        }
        public int Balance
        {
            get { return balance; }
            set
            {
                if (value > 0)
                {
                    balance = value;
                }
                else
                {
                    Console.WriteLine("Ошибка: баланс не может быть отрицательным.");
                }
            }
        }
        public void Deposit(string owner, ref int balance)
        {
            balance += 100;
            Console.WriteLine($"Владелец {owner}, баланс {balance}.");
        }

        public void Withdraf(string owner, ref int balance)
        {
            if (balance > 100)
            {
                balance -= 100;
                Console.WriteLine($"Владелец {owner}, баланс {balance}.");
            }
        }
    }
}

