// Домашнее задание 11.2 Разбить созданные классы (здания, фабричный класс) и тестовый пример в разные
// исходные файлы. Разместить классы в одном пространстве имен. Создать сборку (DLL), включающие эти
// классы. Подключить сборку к проекту и откомпилировать тестовый пример со сборкой. Получить
// исполняемый файл, проверить с помощью утилиты ILDASM, что тестовый пример ссылается на сборку и не
// содержит в себе классов здания и Creator.

using System;

namespace HW10
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Домашнее задание 11.2. Фабрика зданий из отдельной DLL.");

            Zdanie first = Creator.CreateBuild(15, 5, 20);
            Zdanie second = Creator.CreateBuild(27, 9, 72, 2);

            first.DisplayInfo();
            first.GetHightFloor();
            first.GetKvInPadik();

            Console.WriteLine();
            second.DisplayInfo();
            second.GetHightFloor();
            second.GetKvInPadik();

            int number = first.GetNum();
            Console.WriteLine($"Здание №{number} есть в таблице: {Creator.HasBuild(number)}");
            Creator.RemoveBuild(number);
            Console.WriteLine($"Здание №{number} есть в таблице: {Creator.HasBuild(number)}");
            Console.WriteLine($"Здание №{second.GetNum()} есть в таблице: {Creator.HasBuild(second.GetNum())}");
        }
    }
}
