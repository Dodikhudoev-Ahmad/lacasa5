using System;

namespace HomeTask
{
    public static class Cache<T>
    {
        private static List<T> items = new List<T>();

        public static void Add(T obj)
        {
            items.Add(obj);
        }

        public static void Remove(T obj)
        {
            items.Remove(obj);
        }

        public static void GetInfo()
        {
            foreach (var item in items)
            {
                Console.WriteLine(item);
            }
        }
    }
}
