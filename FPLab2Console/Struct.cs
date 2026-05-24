using System;

namespace C_SharpLab2
{
    internal class BankAccountExample
    {
        public enum AccountType
        {
            FixedTermDeposit, // Срочный депозит
            SavingsAccount, //Накопительный счет
            PensionDeposit,
            StudentDeposit,
            ChildDeposit,
            MultiCurrencyDeposit,
            StructuredDeposit,
            IndexLinkedDeposit, //
            CouponDeposit, //"Купонный"  депозит
            CapitalizationDeposit, // Депозит с капитализацией
            TargetDeposit // Целевой депозит

        }

        public struct BankAccount
        {
            public long accNo;
            public decimal accBal;
            public AccountType accType;
        }
        BankAccount UserAccount;
        public void AddDataAboutBankAccount()
        {
            Console.WriteLine("Select account type:");

            int index = 1;
            foreach (AccountType type in Enum.GetValues(typeof(AccountType)))
            {
                Console.WriteLine($"{index}. {type}");
                index++;
            }

            int input;
            while (true)
            {
                Console.Write("Enter number type of account: ");

                if (!int.TryParse(Console.ReadLine(), out input))
                {
                    Console.WriteLine("Please enter a number.");
                    continue;
                }

                if (input < 1 || input > Enum.GetValues(typeof(AccountType)).Length)
                {
                    Console.WriteLine("Number out of range. Try again.");
                    continue;
                }

                break;
            }

            UserAccount.accType = (AccountType)(input - 1);

            while (true)
            {
                Console.Write("Enter account number: ");
                if (long.TryParse(Console.ReadLine(), out UserAccount.accNo))
                    break;

                Console.WriteLine("Invalid account number. Try again.");
            }

            UserAccount.accBal = (decimal)3200.00;
        }
        public void AccountMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Choose action:");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Show account info");
                Console.WriteLine("0. Exit");

                Console.Write("Your choice: ");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                    continue;

                switch (choice)
                {
                    case 1:
                        Deposit();
                        break;
                    case 2:
                        Withdraw();
                        break;
                    case 3:
                        OutputDataAboutBankAccount();
                        break;
                    case 0:
                        return;
                }
            }
        }
        public void Deposit()
        {
            Console.Write("Enter amount to deposit: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            UserAccount.accBal += amount;
            Console.WriteLine("Account successfully credited.");
        }
        public void Withdraw()
        {
            Console.Write("Enter amount to withdraw: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            if (amount > UserAccount.accBal)
            {
                Console.WriteLine("Insufficient funds.");
                return;
            }

            UserAccount.accBal -= amount;
            Console.WriteLine("Withdrawal successful.");
        }
        public void OutputDataAboutBankAccount()
        {
            Console.WriteLine();
            Console.WriteLine("========== ACCOUNT SUMMARY ==========");
            Console.WriteLine($"Account number : {UserAccount.accNo}");
            Console.WriteLine($"Account type   : {UserAccount.accType}");
            Console.WriteLine($"Balance        : {UserAccount.accBal:C}");
            Console.WriteLine("=====================================");
        }
    }
}
