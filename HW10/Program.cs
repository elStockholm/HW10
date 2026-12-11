using System;

namespace _HW10
{
    internal class Program
    {
        //Разбить созданные классы, связанные с банковским счетом, и тестовый пример в разные исходные файлы.
        //Разместить классы в одно пространство имен и создать сборку. Подключить сборку к проекту и откомпилировать тестовый пример со сборкой.
        //Получить исполняемый файл, проверить с помощью утилиты ILDASM, что тестовый пример ссылается на сборку и не содержит в себе классов, связанный с банковским счетом.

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
