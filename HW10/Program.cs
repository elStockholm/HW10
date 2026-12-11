using System;
using System.Collections;
using System.IO;

namespace _HW10
{
    internal class Program
    {
        //Создать новый класс, который будет являться фабрикой объектов класса банковский счет.
        //Изменить модификатор доступа у конструкторов класса банковский счет на internal.
        //Добавить в фабричный класс перегруженные методы создания счета CreateAccount, которые бы вызывали конструктор класса банковский счет и возвращали номер созданного счета.
        //Использовать хеш-таблицу для хранения всех объектов банковских счетов в фабричном классе.
        //В фабричном классе предусмотреть метод закрытия счета, который удаляет счет из хеш-таблицы (методу в качестве параметра передается номер банковского счета).
        //Использовать утилиту ILDASM для просмотра структуры классов.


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

        //Создать новый класс, который будет являться фабрикой объектов класса банковский счет.
        
        //Добавить в фабричный класс перегруженные методы создания счета CreateAccount,
        //которые бы вызывали конструктор класса банковский счет и возвращали номер созданного счета.
        //Использовать хеш-таблицу для хранения всех объектов банковских счетов в фабричном классе.
        //В фабричном классе предусмотреть метод закрытия счета, который удаляет счет из хеш-таблицы
        //(методу в качестве параметра передается номер банковского счета).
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

            public void CloseAccount(long number)
            {
                accounts.Remove(number);
            }

            public bool HasAccount(long number)
            {
                return accounts.ContainsKey(number);
            }
        }

        static void Main()
        {
            AccountFactory factory = new AccountFactory();

            long first = factory.CreateAccount();
            long second = factory.CreateAccount(500m);
            long third = factory.CreateAccount(AccountType.Credit);
            long fourth = factory.CreateAccount(1000m, AccountType.Savings);

            Console.WriteLine($"Номера счетов: {first}, {second}, {third}, {fourth}");
            Console.WriteLine($"Счёт №{second} открыт: {factory.HasAccount(second)}");

            factory.CloseAccount(second);

            Console.WriteLine($"Счёт №{second} открыт: {factory.HasAccount(second)}");
        }
    }
}