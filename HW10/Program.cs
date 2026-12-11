using System;

namespace _HW10
{
    public class ComplexNumber
    {
        private readonly decimal real;
        private readonly decimal imaginary;

        public ComplexNumber(decimal real, decimal imaginary)
        {
            this.real = real;
            this.imaginary = imaginary;
        }

        public static ComplexNumber operator +(ComplexNumber first, ComplexNumber second)
        {
            return new ComplexNumber(first.real + second.real,
                                     first.imaginary + second.imaginary);
        }

        public static ComplexNumber operator -(ComplexNumber first, ComplexNumber second)
        {
            return new ComplexNumber(first.real - second.real,
                                     first.imaginary - second.imaginary);
        }

        public static ComplexNumber operator *(ComplexNumber first, ComplexNumber second)
        {
            decimal real = first.real * second.real - first.imaginary * second.imaginary;
            decimal imaginary = first.real * second.imaginary + first.imaginary * second.real;
            return new ComplexNumber(real, imaginary);
        }

        public static bool operator ==(ComplexNumber first, ComplexNumber second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }

            if (ReferenceEquals(first, null) || ReferenceEquals(second, null))
            {
                return false;
            }

            return first.real == second.real && first.imaginary == second.imaginary;
        }

        public static bool operator !=(ComplexNumber first, ComplexNumber second)
        {
            return !(first == second);
        }

        public override bool Equals(object obj)
        {
            return this == (obj as ComplexNumber);
        }

        public override int GetHashCode()
        {
            return real.GetHashCode() ^ imaginary.GetHashCode();
        }

        public override string ToString()
        {
            if (imaginary < 0)
            {
                return $"{real} - {-imaginary}i";
            }

            return $"{real} + {imaginary}i";
        }
    }

    internal class Program
    {
        // Домашнее задание 12.1 На перегрузку операторов. Описать класс комплексных чисел. Реализовать
        // операцию сложения, умножения, вычитания, проверку на равенство двух комплексных чисел.
        // Переопределить метод ToString() для комплексного числа. Протестировать на простом примере.
        static void Main()
        {
            Console.WriteLine("Домашнее задание 12.1. Операции с комплексными числами.");

            ComplexNumber first = new ComplexNumber(2, 3);
            ComplexNumber second = new ComplexNumber(1, -4);
            ComplexNumber same = new ComplexNumber(2, 3);

            Console.WriteLine($"Первое число: {first}");
            Console.WriteLine($"Второе число: {second}");
            Console.WriteLine($"Сумма: {first + second}");
            Console.WriteLine($"Разность: {first - second}");
            Console.WriteLine($"Произведение: {first * second}");
            Console.WriteLine($"Первое число равно {same}: {first == same}");
            Console.WriteLine($"Первое число отличается от второго: {first != second}");
        }
    }
}
