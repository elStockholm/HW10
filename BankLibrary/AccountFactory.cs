using System.Collections;

namespace _HW10
{
    public class AccountFactory
    {
        private Hashtable accounts = new Hashtable();

        public long CreateAccount()
        {
            return SaveAccount(new BankAccount());
        }

        public long CreateAccount(decimal balance)
        {
            return SaveAccount(new BankAccount(balance));
        }

        public long CreateAccount(AccountType type)
        {
            return SaveAccount(new BankAccount(type));
        }

        public long CreateAccount(decimal balance, AccountType type)
        {
            return SaveAccount(new BankAccount(balance, type));
        }

        private long SaveAccount(BankAccount account)
        {
            long number = account.GetNumber();
            accounts.Add(number, account);
            return number;
        }

        public BankAccount GetAccount(long number)
        {
            return (BankAccount)accounts[number];
        }

        public void CloseAccount(long number)
        {
            accounts.Remove(number);
        }

        public bool HasAccount(long number)
        {
            return accounts.ContainsKey(number);
        }
    }
}
