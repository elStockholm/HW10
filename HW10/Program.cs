using System;

namespace _HW10
{
    public class Book
    {
        public readonly string Title;
        public readonly string Author;
        public readonly string Publisher;

        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }
    }

    public delegate int BookComparison(Book first, Book second);

    public class BookCollection
    {
        private Book[] books;

        public BookCollection(Book[] books)
        {
            this.books = books;
        }

        public void Sort(BookComparison compare)
        {
            for (int i = 0; i < books.Length - 1; i++)
            {
                for (int j = 0; j < books.Length - 1 - i; j++)
                {
                    if (compare(books[j], books[j + 1]) > 0)
                    {
                        Book temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }

        public void DisplayBooks()
        {
            foreach (Book book in books)
            {
                Console.WriteLine($"{book.Title} — {book.Author}, {book.Publisher}");
            }
        }
    }

    internal class Program
    {
        static int CompareByTitle(Book first, Book second)
        {
            return string.Compare(first.Title, second.Title);
        }

        static int CompareByAuthor(Book first, Book second)
        {
            return string.Compare(first.Author, second.Author);
        }

        static int CompareByPublisher(Book first, Book second)
        {
            return string.Compare(first.Publisher, second.Publisher);
        }

        // Домашнее задание 12.2 Написать делегат, с помощью которого реализуется сортировка книг. Книга
        // представляет собой класс с полями Название, Автор, Издательство и конструктором. Создать класс,
        // являющийся контейнером для множества книг (массив книг). В этом классе предусмотреть метод
        // сортировки книг. Критерий сортировки определяется экземпляром делегата, который передается
        // методу в качестве параметра. Каждый экземпляр делегата должен сравнивать книги по какому-то
        // одному полю: названию, автору, издательству.
        static void Main()
        {
            Console.WriteLine("Домашнее задание 12.2. Сортировка книг с помощью делегата.");

            Book[] books =
            {
                new Book("Война и мир", "Лев Толстой", "Эксмо"),
                new Book("Мёртвые души", "Николай Гоголь", "Азбука"),
                new Book("Дубровский", "Александр Пушкин", "АСТ")
            };

            BookCollection collection = new BookCollection(books);
            BookComparison byTitle = CompareByTitle;
            BookComparison byAuthor = CompareByAuthor;
            BookComparison byPublisher = CompareByPublisher;

            Console.WriteLine("\nПо названию:");
            collection.Sort(byTitle);
            collection.DisplayBooks();

            Console.WriteLine("\nПо автору:");
            collection.Sort(byAuthor);
            collection.DisplayBooks();

            Console.WriteLine("\nПо издательству:");
            collection.Sort(byPublisher);
            collection.DisplayBooks();
        }
    }
}
