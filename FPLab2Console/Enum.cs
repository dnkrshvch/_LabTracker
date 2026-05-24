using System;

namespace C_SharpLab2
{
    internal class AccountTypeExample
    {
        public enum AccountType 
        { 
            Checking, 
            Deposit,
            Saving,
            Credit
        }
        AccountType account1 = AccountType.Checking;
        AccountType account2 = AccountType.Deposit;

        public void OutputAccountTypeData()
        {
            Console.WriteLine($"The Customer Account Type is {account1}");
            Console.WriteLine($"The Customer Account Type is {account2}");
        }
    }
}
