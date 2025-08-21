using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Back_System.bankComponents;

namespace Back_System.bankComponents
{
    public class CurrentSystem : BankDefaulfComponents
    {

        public CurrentSystem(string accountName, string password, string accountType) : base(accountName, password, accountType) { }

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
            WithdrawAmount(amount, AccountNumber);
        }
    }
}