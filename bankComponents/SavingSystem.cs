using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Back_System.bankComponents
{
    public class SavingSystem: BankDefaulfComponents
    {
        public SavingSystem(string accountName, string password, string accountType) : base(accountName, password, accountType) { }

        public override void Deposit(decimal amount, string AccountNumber)
        {
            DepositAmount(amount, AccountNumber);
        }

         public override void DisplayAccountInformation(string AccountNumber)
        {
            var accountNo = bankDefaulfComponents.FirstOrDefault(x => x.AccountNumber == AccountNumber);
            if (accountNo != null)
            {
                Console.WriteLine($"My name is {accountNo.AccountName}, " +
                                $"Account Number: {accountNo.AccountNumber}, " +
                                $"Balance: {accountNo.AccountBalance}, " +
                                $"Type: {accountNo.AccountType}");
            }
            else
            {
                Console.WriteLine("Account not found.");
            }

        }

        public override void Withdraw(decimal amount, string AccountNumber)
        {
            var accountInfo = bankDefaulfComponents.FirstOrDefault(x => x.AccountNumber == AccountNumber);
            if (accountInfo != null && accountInfo.AccountBalance - amount >= 1000)
            {
                accountInfo.AccountBalance -= amount;
                Console.WriteLine($"Withdrawal successful. New balance: {accountInfo.AccountBalance}");
            }
            else
            {
                Console.WriteLine("Withdrawal not allowed. Minimum balance of 1000 must be maintained.");
            }

        }
    }
}