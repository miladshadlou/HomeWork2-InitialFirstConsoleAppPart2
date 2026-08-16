using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2.Task2
{
    internal class BankAccont
    {
        private int balance;
        public void Deposit(double amount)
        {
            balance += (int)amount;
            Console.WriteLine($"Deposit {amount} completed successfully");
        }
        public void Withdraw(double amount)
        {

            if (amount > balance)
            {
                Console.WriteLine("Insufficient balance");
            }
            else
            {
                balance -= (int)amount;
                Console.WriteLine($"Withdraw {amount} completed successfully");
            }
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Your balance is : ${balance}");
        }
    }
}
