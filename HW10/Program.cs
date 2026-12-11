using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace _HW10
{
    internal class Student
    {
        public readonly string Name;
        public readonly string Group;

        public Student(string name, string group)
        {
            Name = name;
            Group = group;
        }

        public string GetFileEntry()
        {
            return Name + ";" + Group;
        }

        public override string ToString()
        {
            return $"{Name}, группа {Group}";
        }
    }

    internal class Program
    {
        static Dictionary<string, List<Student>> ReadGroups(string path)
        {
            Dictionary<string, List<Student>> groups = new Dictionary<string, List<Student>>();
            HashSet<string> entries = new HashSet<string>();

            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(';');
                if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) ||
                    string.IsNullOrWhiteSpace(parts[1]) || line.Contains("\t"))
                {
                    throw new FormatException("В students.txt каждая строка должна быть в формате ФИО;Группа.");
                }

                Student student = new Student(parts[0].Trim(), parts[1].Trim());
                if (entries.Add(student.GetFileEntry()))
                {
                    if (!groups.ContainsKey(student.Group))
                    {
                        groups.Add(student.Group, new List<Student>());
                    }

                    groups[student.Group].Add(student);
                }
            }

            return groups;
        }

        static HashSet<string> ReadRecentParticipants(string path)
        {
            HashSet<string> participants = new HashSet<string>();
            if (!File.Exists(path))
            {
                return participants;
            }

            string[] events = File.ReadAllLines(path);
            int eventsRead = 0;
            for (int i = events.Length - 1; i >= 0 && eventsRead < 3; i--)
            {
                if (string.IsNullOrWhiteSpace(events[i]))
                {
                    continue;
                }

                // После даты розыгрыша, названия и даты мероприятия идут участники.
                string[] parts = events[i].Split('\t');
                for (int j = 3; j < parts.Length; j++)
                {
                    participants.Add(parts[j]);
                }

                eventsRead++;
            }

            return participants;
        }

        static List<Student> DrawParticipants(Dictionary<string, List<Student>> groups,
                                              int placesPerGroup,
                                              HashSet<string> recentParticipants)
        {
            List<Student> selected = new List<Student>();
            Random random = new Random();

            foreach (List<Student> group in groups.Values)
            {
                List<Student> candidates = new List<Student>(group);
                for (int place = 0; place < placesPerGroup; place++)
                {
                    // Один билет у каждого кандидата и ещё один, если его не было
                    // среди участников последних трёх мероприятий.
                    List<Student> tickets = new List<Student>();
                    foreach (Student candidate in candidates)
                    {
                        tickets.Add(candidate);
                        if (!recentParticipants.Contains(candidate.GetFileEntry()))
                        {
                            tickets.Add(candidate);
                        }
                    }

                    Student winner = tickets[random.Next(tickets.Count)];
                    selected.Add(winner);
                    candidates.Remove(winner);
                }
            }

            return selected;
        }

        static void SaveEvent(string folder, string historyPath, string name, DateTime date,
                              int placesPerGroup, List<Student> selected)
        {
            DateTime drawDate = DateTime.Now;
            string eventPath = Path.Combine(folder, $"event_{drawDate:yyyyMMdd_HHmmss_fffffff}.txt");
            File.WriteAllLines(eventPath, new[]
            {
                $"Мероприятие: {name}",
                $"Дата: {date:dd.MM.yyyy}",
                $"Участников от каждой группы: {placesPerGroup}",
                "Выбранные участники:"
            });

            List<string> participantLines = new List<string>();
            List<string> historyFields = new List<string>
            {
                drawDate.ToString("dd.MM.yyyy HH:mm:ss"),
                name,
                date.ToString("dd.MM.yyyy")
            };

            foreach (Student student in selected)
            {
                participantLines.Add(student.ToString());
                historyFields.Add(student.GetFileEntry());
            }

            File.AppendAllLines(eventPath, participantLines);
            File.AppendAllText(historyPath, string.Join("\t", historyFields) + Environment.NewLine);
            Console.WriteLine($"Файл мероприятия: {eventPath}");
            Console.WriteLine($"История розыгрышей: {historyPath}");
        }

        static void RunDraw()
        {
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            string studentPath = Path.Combine(folder, "students.txt");
            string historyPath = Path.Combine(folder, "history.txt");

            Console.WriteLine($"Список студентов: {studentPath}");
            Dictionary<string, List<Student>> groups = ReadGroups(studentPath);
            if (groups.Count < 2)
            {
                Console.WriteLine("Для розыгрыша нужны хотя бы две группы.");
                return;
            }

            Console.Write("Введите название мероприятия: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name) || name.Contains("\t"))
            {
                Console.WriteLine("Укажите название без табуляции.");
                return;
            }

            Console.Write("Введите дату мероприятия (дд.мм.гггг): ");
            DateTime date;
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out date))
            {
                Console.WriteLine("Дата введена неверно.");
                return;
            }

            Console.Write("Введите число участников от каждой группы: ");
            int placesPerGroup;
            if (!int.TryParse(Console.ReadLine(), out placesPerGroup) || placesPerGroup < 1)
            {
                Console.WriteLine("Число участников должно быть положительным целым.");
                return;
            }

            foreach (string group in groups.Keys)
            {
                if (groups[group].Count < placesPerGroup)
                {
                    Console.WriteLine($"В группе {group} недостаточно студентов.");
                    return;
                }
            }

            HashSet<string> recentParticipants = ReadRecentParticipants(historyPath);
            List<Student> selected = DrawParticipants(groups, placesPerGroup, recentParticipants);
            SaveEvent(folder, historyPath, name.Trim(), date, placesPerGroup, selected);

            Console.WriteLine("Результаты розыгрыша:");
            foreach (Student student in selected)
            {
                Console.WriteLine(student);
            }
        }

        // Задача 1. Студентам периодически необходимо участвовать в различных мероприятиях (студенты могут
        // быть в разных группах). Участвовать каждый студент во всех мероприятиях не должен. Однако
        // существуют студенты-халявщики, которые не хотят делать вообще ничего. Поэтому было решено, что
        // человек, не участвовавший ни в одном из последних трех мероприятий с большей вероятностью будет
        // выбран в качестве участника. Необходимо создать программу, которая будет из текстового файла
        // считывать всех студентов и их принадлежность к группе. Далее пользователь создает мероприятие с
        // необходимым количеством участников, оно записывается в специально созданный файл. Далее
        // дозаписать в файл с мероприятием всех участников мероприятия. Пример: Мероприятие «Театральная
        // постановка» на 30.11.2022. От каждой группы нужно 3 человека. Провести розыгрыш при наличие как
        // минимум двух групп. Создать (если его еще нет) файл для отслеживания всех мероприятий, записать
        // в него: Дата розыгрыша; Розыгрыш; Список выбранных студентов с их группой.
        static void Main()
        {
            Console.WriteLine("Задача 1. Розыгрыш участников мероприятия по группам.");

            try
            {
                RunDraw();
            }
            catch (FormatException error)
            {
                Console.WriteLine(error.Message);
            }
            catch (IOException error)
            {
                Console.WriteLine($"Не удалось прочитать или записать файл: {error.Message}");
            }
            catch (UnauthorizedAccessException error)
            {
                Console.WriteLine($"Нет доступа к файлу: {error.Message}");
            }
        }
    }
}
