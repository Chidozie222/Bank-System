    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    namespace Back_System.bankComponents
    {
    public abstract class BankDefaulfComponents : IBankComponentInterface
    {
        public string AccountName { get; set; }
        public string Password { get; set; }
        public string AccountNumber { get; protected set; }
        public decimal? AccountBalance { get; set; }
        public string AccountType { get; set; }


        static public List<BankDefaulfComponents> bankDefaulfComponents = new List<BankDefaulfComponents>();


        int AccountNumberGenerator()
        {
            Random random = new Random();
            return random.Next();
        }

        public BankDefaulfComponents(string accountName, string password, string accountType)
        {
            this.AccountName = accountName;
            this.Password = password.ToString();
            this.AccountBalance = 0;
            this.AccountNumber = AccountNumberGenerator().ToString();
            this.AccountType = accountType.ToLower();

            var accountNo = bankDefaulfComponents.FirstOrDefault(x => x.AccountNumber == this.AccountNumber);

            if (accountNo == null)
            {
                bankDefaulfComponents.Add(this);
                Console.WriteLine("successfully created");
                Console.WriteLine($"My name is {this.AccountName} and My Account Number is {this.AccountNumber}. I have {this.AccountBalance}");
            }

        }

        public abstract void Deposit(decimal amount, string AccountNumber);

        public abstract void Withdraw(decimal amount, string AccountNumber);

        public abstract void DisplayAccountInformation(string AccountNumber);


        public void DepositAmount(decimal amount, string AccountNumber)
        {
            var accountInfo = bankDefaulfComponents.FirstOrDefault(x => x.AccountNumber == AccountNumber);

            if (accountInfo?.AccountName != null)
            {
                accountInfo.AccountBalance += amount;
                Console.WriteLine($"Your balance now is {accountInfo.AccountBalance}");
            }
        }
        public void WithdrawAmount(decimal amount, string AccountNumber)
        {
            var accountInfo = bankDefaulfComponents.FirstOrDefault(x => x.AccountNumber == AccountNumber);

            if (accountInfo?.AccountName != null && accountInfo.AccountBalance > amount)
            {
                accountInfo.AccountBalance -= amount;
                Console.WriteLine($"Your balance now is {accountInfo.AccountBalance}");
            }
            else
            {
                Console.WriteLine("Insufficent credit balance");
            }
        }

        public void Transfer(string senderAccountNumber, string receiverAccountNumber, decimal amount)
        {
            var sender = bankDefaulfComponents.FirstOrDefault(x => x.AccountNumber == senderAccountNumber);
            var receiver = bankDefaulfComponents.FirstOrDefault(x => x.AccountNumber == receiverAccountNumber);

            void tranferFunction()
            {
                sender.AccountBalance -= amount;
                receiver.AccountBalance += amount;
                Console.WriteLine($"{receiver.AccountName} has receivered {amount} from {sender.AccountName}");
                Console.WriteLine($"{sender.AccountName}'s Account Balance is {sender.AccountBalance}");
                Console.WriteLine($"{receiver.AccountName}'s Account Balance is {receiver.AccountBalance}");
            }

            if (sender != null && receiver != null)
            {
                if (sender.AccountType == "saving" && sender.AccountBalance - amount > 1000 && sender.AccountBalance > amount)
                {
                    tranferFunction();
                }
                else if (sender.AccountType == "current" && sender.AccountBalance > amount)
                {
                    tranferFunction();
                }
                else
                {
                    Console.WriteLine("Insufficent credit balance");
                }
            }
        }
        }
    }
