using System.Collections.Generic;
using System.Linq;

namespace FurnitureStore_Шаповалова.Classes
{
    public class Korzina
    {
        public static List<KorzinaLine> Lines = new List<KorzinaLine>();

        public static int TotalCount => Lines.Sum(l => l.Count);

        public static int TotalSum => Lines.Sum(l => l.Item.price * l.Count);

        public static void Add(Item item, int count)
        {
            if (count <= 0) return;
            var line = Lines.FirstOrDefault(l => l.Item == item);
            if (line == null)
                Lines.Add(new KorzinaLine { Item = item, Count = count });
            else
                line.Count += count;
        }

        public static void Clear()
        {
            Lines.Clear();
        }
    }

    public class KorzinaLine
    {
        public Item Item { get; set; }
        public int Count { get; set; }

        public int Sum => Item.price * Count;
    }
}