namespace FurnitureStore_Шаповалова.Classes
{
    public class Item
    {
        public string name { get; set; }
        public int price { get; set; }
        public string src { get; set; }
        public string Category { get; set; }

        public Item(string name, int price, string src)
        {
            this.name = name;
            this.price = price;ж
            this.src = src;
        }

        public Item(string name, int price, string src, string category) : this(name, price, src)
        {
            Category = category;
        }
    }
}