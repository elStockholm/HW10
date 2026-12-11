using System;
using System.Collections;
using System.IO;

namespace _HW10
{
    public enum AccountType
    {
        Debit,
        Credit,
        Savings
    }
    public class BankTransaction
    {
        public readonly DateTime TransactionDate;
        public readonly decimal Amount;
        public BankTransaction(decimal amount)
        {
            this.Amount = amount;
            this.TransactionDate = DateTime.Now;
        }
    }

    public class BankAccount : IDisposable
    {
        private static long lastNumber = 0;

        private string GetTypeName(AccountType type)
        {
            switch (type)
            {
                case AccountType.Debit:
                    return "Дебетовый";
                case AccountType.Credit:
                    return "Кредитный";
                case AccountType.Savings:
                    return "Сберегательный";
                default:
                    return "Неизвестный";
            }
        }

        private long Number;
        private decimal Balance;
        private AccountType Type;

        private Queue transactions = new Queue();

        //Изменить модификатор доступа у конструкторов класса банковский счет на internal.

        internal BankAccount()
        {
            this.Number = GenerateNumber();
        }
        internal BankAccount(decimal balance)
        {
            this.Number = GenerateNumber();
            this.Balance = balance;
        }
        internal BankAccount(AccountType type)
        {
            this.Number = GenerateNumber();
            this.Type = type;
        }
        internal BankAccount(decimal balance, AccountType type)
        {
            this.Number = GenerateNumber();
            this.Balance = balance;
            this.Type = type;
        }
        private static long GenerateNumber()
        {
            lastNumber++;
            return lastNumber;
        }
        public long GetNumber()
        {
            return Number;
        }

        public decimal GetBalance()
        {
            return Balance;
        }

        public AccountType GetAccountType()
        {
            return Type;
        }

        public static bool operator ==(BankAccount first, BankAccount second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }

            if (ReferenceEquals(first, null) || ReferenceEquals(second, null))
            {
                return false;
            }

            return first.Number == second.Number &&
                   first.Balance == second.Balance &&
                   first.Type == second.Type;
        }

        public static bool operator !=(BankAccount first, BankAccount second)
        {
            return !(first == second);
        }

        public override bool Equals(object obj)
        {
            return this == (obj as BankAccount);
        }

        public override int GetHashCode()
        {
            return Number.GetHashCode();
        }

        public override string ToString()
        {
            return $"Номер счёта: {Number}, баланс: {Balance}, тип: {GetTypeName(Type)}";
        }


        public void DisplayInfo()
        {
            Console.WriteLine($"Номер счета: {Number}");
            Console.WriteLine($"Баланс: {Balance}");
            Console.WriteLine($"Тип счета: {GetTypeName(Type)}");
        }
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;

                BankTransaction transaction = new BankTransaction(amount);
                transactions.Enqueue(transaction);

                Console.WriteLine("Успешно");
            }
            else
            {
                Console.WriteLine("Сумма для пополнения должна быть больше нуля.");
            }
        }
        public void AntiDeposit(decimal amount)
        {
            if (amount > 0)
            {
                if (amount <= Balance)
                {
                    Balance -= amount;

                    BankTransaction transaction = new BankTransaction(-amount);
                    transactions.Enqueue(transaction);

                    Console.WriteLine("Успешно");
                }
                else
                {
                    Console.WriteLine("Не удалось снять");
                }
            }
            else
            {
                Console.WriteLine("Сумма для снятия должна быть больше нуля.");
            }
        }
        public void Transfer(BankAccount toAccount, decimal amount)
        {
            if (amount > 0)
            {
                if (this.Balance >= amount)
                {
                    this.Balance -= amount;
                    this.transactions.Enqueue(new BankTransaction(-amount));

                    toAccount.Balance += amount;
                    toAccount.transactions.Enqueue(new BankTransaction(amount));

                    Console.WriteLine("Успешно");
                }
                else
                {
                    Console.WriteLine("Не удалось перевести: недостаточно средств");
                }
            }
            else
            {
                Console.WriteLine("Сумма для перевода должна быть больше нуля.");
            }
        }
        public void DisplayTransactions()
        {
            Console.WriteLine($"\nИстория операций для счета");

            if (transactions.Count == 0)
            {
                Console.WriteLine("Операций по данному счету пока не было.");
            }
            else
            {
                foreach (BankTransaction transaction in transactions)
                {
                    if (transaction.Amount > 0)
                    {
                        Console.WriteLine($"[{transaction.TransactionDate}] Пополнение: {transaction.Amount}");
                    }
                    else
                    {
                        decimal amountWithoutMinus = transaction.Amount * -1;

                        Console.WriteLine($"[{transaction.TransactionDate}] Списание: {amountWithoutMinus}");
                    }
                }
            }
        }
        public void Dispose()
        {
            string fileName = $"Transactions_{Number}.txt";
            string fileText = $"\nИстория операций для счета {Number}";

            if (transactions.Count == 0)
            {
                fileText += "Операций по данному счету не было\n";
            }
            else
            {
                foreach (BankTransaction transaction in transactions)
                {
                    if (transaction.Amount > 0)
                    {
                        fileText += $"[{transaction.TransactionDate}] Пополнение: {transaction.Amount}\n";
                    }
                    else
                    {
                        decimal amountWithoutMinus = transaction.Amount * -1;
                        fileText += $"[{transaction.TransactionDate}] Списание: {amountWithoutMinus}\n";
                    }
                }
            }
            fileText += "----\n";
            File.AppendAllText(fileName, fileText);
            GC.SuppressFinalize(this);
        }
    }
}