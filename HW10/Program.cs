using System;

namespace _HW10
{
    internal class Program
    {
        // Упражнение 12.1 Для класса банковский счет переопределить операторы == и != для сравнения
        // информации в двух счетах. Переопределить метод Equals аналогично оператору ==, не забыть
        // переопределить метод GetHashCode(). Переопределить метод ToString() для печати информации о
        // счете. Протестировать функционирование переопределенных методов и операторов на простом примере.
        static void Main()
        {
            Console.WriteLine("Упражнение 12.1. Сравнение банковских счетов.");

            AccountFactory factory = new AccountFactory();
            long firstNumber = factory.CreateAccount(500m, AccountType.Debit);
            long secondNumber = factory.CreateAccount(500m, AccountType.Debit);
            BankAccount first = factory.GetAccount(firstNumber);
            BankAccount second = factory.GetAccount(secondNumber);
            BankAccount sameAccount = factory.GetAccount(firstNumber);

            Console.WriteLine(first);
            Console.WriteLine(second);
            Console.WriteLine($"Первый счёт == тот же счёт: {first == sameAccount}");
            Console.WriteLine($"Первый счёт != второй счёт: {first != second}");
            Console.WriteLine($"Equals для одного счёта: {first.Equals(sameAccount)}");
            Console.WriteLine($"Equals для разных счетов: {first.Equals(second)}");
            Console.WriteLine($"Хеш-коды одного счёта совпадают: {first.GetHashCode() == sameAccount.GetHashCode()}");
            Console.WriteLine($"Первый счёт == null: {first == null}");
        }
    }
}
