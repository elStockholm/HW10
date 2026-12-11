using System.Collections;

namespace HW10
{
    public class Creator
    {
        private static Hashtable buildings = new Hashtable();

        private Creator()
        {
        }

        public static Zdanie CreateBuild(int hight, int floors, int kv)
        {
            return SaveBuild(new Zdanie(hight, floors, kv));
        }

        public static Zdanie CreateBuild(int hight, int floors, int kv, int padik)
        {
            return SaveBuild(new Zdanie(hight, floors, kv, padik));
        }

        private static Zdanie SaveBuild(Zdanie building)
        {
            buildings.Add(building.GetNum(), building);
            return building;
        }

        public static void RemoveBuild(int number)
        {
            buildings.Remove(number);
        }

        public static bool HasBuild(int number)
        {
            return buildings.ContainsKey(number);
        }
    }
}
