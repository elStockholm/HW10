using System;

namespace _HW10
{
    internal class EventSource
    {
        public event Action<string> EventHappened;

        public void Announce(string eventName)
        {
            EventHappened?.Invoke(eventName);
        }
    }

    internal class Person
    {
        private string name;
        private string hobby;
        private string reaction;

        public Person(string name, string hobby, string reaction)
        {
            this.name = name;
            this.hobby = hobby;
            this.reaction = reaction;
        }

        public void ReactToEvent(string eventName)
        {
            if (string.Equals(hobby, eventName, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"{name}: {reaction}");
            }
        }
    }

    internal class Program
    {
        // Задача 2. У каждого есть хобби. Написать программу для слежения за интересующим вас событием
        // (выход сериала, концерт и т.д.) Создать не менее трех человек с разными увлечениями.
        // Пользователь вводит (можно из заранее определенного списка) событие. Если событие совпало с
        // увлечением кого-либо, вывести его реакцию на событие.
        static void Main()
        {
            Console.WriteLine("Задача 2. Реакции людей на события, связанные с их увлечениями.");

            EventSource source = new EventSource();
            Person anna = new Person("Анна", "Выход сериала", "Наконец-то! Сегодня посмотрю первую серию.");
            Person max = new Person("Максим", "Концерт", "Куплю билет на концерт!");
            Person olga = new Person("Ольга", "Выставка картин", "Схожу на выставку в выходные.");

            source.EventHappened += anna.ReactToEvent;
            source.EventHappened += max.ReactToEvent;
            source.EventHappened += olga.ReactToEvent;

            Console.WriteLine("Выбери событие:");
            Console.WriteLine("1. Выход сериала");
            Console.WriteLine("2. Концерт");
            Console.WriteLine("3. Выставка картин");
            Console.WriteLine("4. Футбольный матч");
            Console.Write("Введи номер от 1 до 4: ");

            string eventName;
            switch (Console.ReadLine())
            {
                case "1":
                    eventName = "Выход сериала";
                    break;
                case "2":
                    eventName = "Концерт";
                    break;
                case "3":
                    eventName = "Выставка картин";
                    break;
                case "4":
                    eventName = "Футбольный матч";
                    break;
                default:
                    Console.WriteLine("Неизвестный номер события.");
                    return;
            }

            Console.WriteLine($"Событие: {eventName}");
            source.Announce(eventName);
        }
    }
}
