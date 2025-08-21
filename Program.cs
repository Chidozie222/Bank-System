using Back_System.bankComponents;

namespace Back_System
{
    class Program
    {
        static void Main()
        {

            BankDefaulfComponents getBankUserInformationFunction(string accountNumber)
            {
                var account = BankDefaulfComponents.bankDefaulfComponents.FirstOrDefault(x => x.AccountNumber == accountNumber);
                return account!;
            }
            BankDefaulfComponents? bank = null;

            while (true)
            {
                Console.WriteLine("Enter main menu choice:");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Display Account information");
                Console.WriteLine("5. Transfer");
                Console.WriteLine("Any other key to Exit");

                string? mainChoice = Console.ReadLine();

                switch (mainChoice)
                {
                    case "1":
                        Console.WriteLine("Enter account type (1 = Current, 2 = Savings):");
                        string? accountType = Console.ReadLine();

                        Console.Write("Enter Name: ");
                        string? name = Console.ReadLine();

                        Console.Write("Enter Password: ");
                        string? password = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
                        {
                            Console.WriteLine("Name and password cannot be empty!");
                            break;
                        }

                        if (accountType == "1")
                        {
                            new CurrentSystem(name, password, "current");
                            Console.WriteLine("Current account created successfully!");
                        }
                        else if (accountType == "2")
                        {
                            new SavingSystem(name, password, "saving");
                            Console.WriteLine("Savings account created successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Invalid account type.");
                        }
                        break;

                    case "2":
                        Console.Write("Enter account number: ");
                        string? accountNumber = Console.ReadLine();

                        Console.Write("Enter deposit amount: ");
                        string? depositInput = Console.ReadLine();

                        if (decimal.TryParse(depositInput, out decimal depositAmount))
                        {
                            bank = getBankUserInformationFunction(accountNumber!);
                            if (bank != null)
                            {
                                bank.Deposit(depositAmount, accountNumber!);
                            }
                            else
                            {
                                Console.WriteLine("No account exists yet.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount.");
                        }
                        break;

                    case "3":
                        Console.Write("Enter account number: ");
                        string? accountNumber1 = Console.ReadLine();

                        Console.Write("Enter withdraw amount: ");
                        string? withdrawInput = Console.ReadLine();

                        if (decimal.TryParse(withdrawInput, out decimal withdrawAmount))
                        {
                            bank = getBankUserInformationFunction(accountNumber1!);
                            if (bank != null)
                            {
                                bank.Withdraw(withdrawAmount, accountNumber1!);
                            }
                            else
                            {
                                Console.WriteLine("No account exists yet.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount.");
                        }
                        break;
                    case "4":
                        Console.Write("Enter account number: ");
                        string? accountNumber2 = Console.ReadLine();
                        if (bank != null)
                        {
                            bank.DisplayAccountInformation(accountNumber2!);
                        }
                        else
                        {
                            Console.WriteLine("No account exists yet.");
                        }
                        break;
                    case "5":
                        Console.Write("Enter the sender account number: ");
                        string? senderAccountNumber = Console.ReadLine();
                        Console.Write("Enter the receiver account number: ");
                        string? receiverAccountNumber = Console.ReadLine();
                        Console.Write("Enter tranfer amount: ");
                        string? tranferAmountInput = Console.ReadLine();

                        if (decimal.TryParse(tranferAmountInput, out decimal tranferAmount) && !string.IsNullOrWhiteSpace(senderAccountNumber) && !string.IsNullOrWhiteSpace(receiverAccountNumber))
                        {
                            bank = getBankUserInformationFunction(senderAccountNumber!);

                            if (bank != null)
                            {
                                bank.Transfer(senderAccountNumber, receiverAccountNumber, tranferAmount);
                            }
                        }
                        break;

                    default:
                        Console.WriteLine("Goodbye!");
                        return; // exit program
                }
            }
        }
    }
}
