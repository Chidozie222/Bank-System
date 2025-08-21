using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Back_System.bankComponents
{
    public interface IBankComponentInterface
    {
        void Deposit(decimal amount, String AccountNumber);
        void Withdraw(decimal amount, String AccountNumber);
        void DisplayAccountInformation(String AccountNumber);
    }
}