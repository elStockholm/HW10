using System;

namespace HW10
{
    public class Zdanie
    {
        private static int genNum = 1;
        private static int GenerateNum()
        {
            genNum += 1;
            return genNum;
        }
        private readonly int Num;
        private int Hight;
        private int Floors;
        private int Kv;
        private int Padik;
        internal Zdanie(int hight, int floors, int kv)
            : this(hight, floors, kv, 1)
        {
        }

        internal Zdanie(int hight, int floors, int kv, int padik)
        {
            Num = GenerateNum();
            Hight = hight;
            Floors = floors;
            Kv = kv;
            Padik = padik;
        }

        public void SetHight(int hight)
        {
            this.Hight = hight;
        }
        public void SetFloors(int floors)
        {
            this.Floors = floors;
        }
        public void SetKv(int kv)
        {
            this.Kv = kv;
        }
        public void SetPadik(int padik)
        {
            this.Padik = padik;
        }
        public int GetNum()
        {
            return this.Num;
        }
        public int GetHight()
        {
            return this.Hight;
        }
        public int GetFloors()
        {
            return this.Floors;
        }
        public int GetKv()
        {
            return this.Kv;
        }
        public int GetPadik()
        {
            return this.Padik;
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Номер здания: {Num}");
            Console.WriteLine($"Высота здания: {Hight}");
            Console.WriteLine($"Количество этажей в здании: {Floors}");
            Console.WriteLine($"Количество квартир в здании: {Kv}");
            Console.WriteLine($"Количество подьездов в здании {Padik}");
        }
        public void GetHightFloor()
        {
            double HightFloor = (double)this.Hight / (double)this.Floors;
            Console.WriteLine($"Высота одного этажа в здании равна {HightFloor:F2}");
        }
        public void GetKvInPadik()
        {
            int KvInPadik = (int)this.Kv / (int)this.Padik;
            Console.WriteLine($"Количество квартир в одном подьезде равно {KvInPadik}");
        }
    }

    //создать новый класс
    //Creator, который будет являться фабрикой объектов класса здания. Для этого изменить модификатор
    //доступа к конструкторам класса, в новый созданный класс добавить перегруженные фабричные методы
    //CreateBuild для создания объектов класса здания. В классе Creator все методы сделать статическими,
    //конструктор класса сделать закрытым. Для хранения объектов класса здания в классе Creator
    //использовать хеш-таблицу. Предусмотреть возможность удаления объекта здания по его уникальному
    //номеру из хеш-таблицы. Создать тестовый пример, работающий с созданными классами.
}
