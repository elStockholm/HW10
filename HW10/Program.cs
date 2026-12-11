using System;

namespace _HW10
{
    public class RationalNumber
    {
        private readonly int numerator;
        private readonly int denominator;

        public RationalNumber(int numerator, int denominator)
            : this((long)numerator, denominator)
        {
        }

        private RationalNumber(long numerator, long denominator)
        {
            if (denominator == 0)
            {
                throw new DivideByZeroException("Знаменатель не может быть нулём.");
            }

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            long divisor = FindGcd(Math.Abs(numerator), denominator);
            this.numerator = checked((int)(numerator / divisor));
            this.denominator = checked((int)(denominator / divisor));
        }

        private static long FindGcd(long first, long second)
        {
            while (second != 0)
            {
                long remainder = first % second;
                first = second;
                second = remainder;
            }

            return first;
        }

        private static int Compare(RationalNumber first, RationalNumber second)
        {
            long left = (long)first.numerator * second.denominator;
            long right = (long)second.numerator * first.denominator;
            return left.CompareTo(right);
        }

        public static bool operator ==(RationalNumber first, RationalNumber second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }

            if (ReferenceEquals(first, null) || ReferenceEquals(second, null))
            {
                return false;
            }

            return first.numerator == second.numerator &&
                   first.denominator == second.denominator;
        }

        public static bool operator !=(RationalNumber first, RationalNumber second)
        {
            return !(first == second);
        }

        public override bool Equals(object obj)
        {
            return this == (obj as RationalNumber);
        }

        public override int GetHashCode()
        {
            return numerator.GetHashCode() ^ denominator.GetHashCode();
        }

        public static bool operator <(RationalNumber first, RationalNumber second)
        {
            return Compare(first, second) < 0;
        }

        public static bool operator >(RationalNumber first, RationalNumber second)
        {
            return Compare(first, second) > 0;
        }

        public static bool operator <=(RationalNumber first, RationalNumber second)
        {
            return Compare(first, second) <= 0;
        }

        public static bool operator >=(RationalNumber first, RationalNumber second)
        {
            return Compare(first, second) >= 0;
        }

        public static RationalNumber operator +(RationalNumber first, RationalNumber second)
        {
            long numerator = (long)first.numerator * second.denominator +
                             (long)second.numerator * first.denominator;
            long denominator = (long)first.denominator * second.denominator;
            return new RationalNumber(numerator, denominator);
        }

        public static RationalNumber operator -(RationalNumber first, RationalNumber second)
        {
            long numerator = (long)first.numerator * second.denominator -
                             (long)second.numerator * first.denominator;
            long denominator = (long)first.denominator * second.denominator;
            return new RationalNumber(numerator, denominator);
        }

        public static RationalNumber operator *(RationalNumber first, RationalNumber second)
        {
            return new RationalNumber((long)first.numerator * second.numerator,
                                      (long)first.denominator * second.denominator);
        }

        public static RationalNumber operator /(RationalNumber first, RationalNumber second)
        {
            return new RationalNumber((long)first.numerator * second.denominator,
                                      (long)first.denominator * second.numerator);
        }

        public static RationalNumber operator %(RationalNumber first, RationalNumber second)
        {
            // Приводим дроби к общему знаменателю и берём остаток числителей.
            long left = (long)first.numerator * second.denominator;
            long right = (long)second.numerator * first.denominator;
            return new RationalNumber(left % right, (long)first.denominator * second.denominator);
        }

        public static RationalNumber operator ++(RationalNumber number)
        {
            return number + 1;
        }

        public static RationalNumber operator --(RationalNumber number)
        {
            return number - 1;
        }

        public static implicit operator RationalNumber(int value)
        {
            return new RationalNumber(value, 1);
        }

        public static explicit operator int(RationalNumber number)
        {
            return number.numerator / number.denominator;
        }

        public static explicit operator float(RationalNumber number)
        {
            return (float)number.numerator / number.denominator;
        }

        public static explicit operator RationalNumber(float value)
        {
            // При переводе float округляем до шести знаков после запятой.
            const int scale = 1000000;
            long numerator = checked((long)Math.Round((double)value * scale));
            return new RationalNumber(numerator, (long)scale);
        }

        public override string ToString()
        {
            return $"{numerator}/{denominator}";
        }
    }

    internal class Program
    {
        // Упражнение 12.2 Создать класс рациональных чисел. В классе два поля – числитель и знаменатель.
        // Предусмотреть конструктор. Определить операторы ==, != (метод Equals()), <, >, <=, >=, +, – ,
        // ++, --. Переопределить метод ToString() для вывода дроби. Определить операторы преобразования
        // типов между типом дробь, float, int. Определить операторы *, /, %.
        static void Main()
        {
            Console.WriteLine("Упражнение 12.2. Операции с рациональными числами.");

            RationalNumber first = new RationalNumber(3, 4);
            RationalNumber second = new RationalNumber(1, 2);
            RationalNumber same = new RationalNumber(-6, -8);

            Console.WriteLine($"Числа: {first} и {second}");
            Console.WriteLine($"{first} == {same}: {first == same}, Equals: {first.Equals(same)}");
            Console.WriteLine($"{first} != {second}: {first != second}");
            Console.WriteLine($"{first} < {second}: {first < second}");
            Console.WriteLine($"{first} > {second}: {first > second}");
            Console.WriteLine($"{first} <= {same}: {first <= same}");
            Console.WriteLine($"{first} >= {same}: {first >= same}");
            Console.WriteLine($"Сумма: {first + second}");
            Console.WriteLine($"Разность: {first - second}");
            Console.WriteLine($"Произведение: {first * second}");
            Console.WriteLine($"Частное: {first / second}");
            Console.WriteLine($"Остаток: {first % second}");

            RationalNumber number = first;
            number++;
            Console.WriteLine($"После ++: {number}");
            number--;
            Console.WriteLine($"После --: {number}");

            RationalNumber fromInt = 3;
            RationalNumber fromFloat = (RationalNumber)0.75f;
            Console.WriteLine($"Из int: {fromInt}, из float: {fromFloat}");
            Console.WriteLine($"В int: {(int)fromInt}, в float: {(float)first}");
        }
    }
}
