using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;
using FurnitureStore_Шаповалова.Classes;

namespace FurnitureStore_Шаповалова.Pages
{
    public partial class Main : Page
    {
        public List<Item> items = new List<Item>();
        public List<Item> allItems = new List<Item>();
        private string _currentCategory = "Все";

        public Main()
        {
            InitializeComponent();

            allItems.Add(new Item("Кровать", 15000, "bed.jpg", "Спальня"));
            allItems.Add(new Item("Стул", 3500, "chair.jpg", "Кухня"));
            allItems.Add(new Item("Диван", 28000, "divan.jpg", "Гостиная"));
            allItems.Add(new Item("Комод", 12000, "komod.jpg", "Спальня"));
            allItems.Add(new Item("Стол", 8000, "stol.jpg", "Кухня"));

            items = new List<Item>(allItems);
            LoadItems();
            UpdateCartButton();
        }

        public Main(string category) : this()
        {
            _currentCategory = category;
            if (category == "Все")
            {
                items = new List<Item>(allItems);
            }
            else
            {
                items = allItems.FindAll(i => i.Category == category);
            }
            LoadItems();
        }
        д
        public void LoadItems()
        {
            parent.Children.Clear();
            foreach (Item item in items)
            {
                parent.Children.Add(new Elements.Item(item));
            }
        }

        public void UpdateCartButton()
        {
            btnCart.Content = $"Корзина ({Korzina.TotalCount})";
        }

        private void btnCart_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                $"Товаров: {Korzina.TotalCount} шт.\n" +
                $"Общая стоимость: {Korzina.TotalSum} р.",
                "Корзина");
        }

        private void btnCategories_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            var frame = window?.FindName("frame") as Frame;
            frame?.Navigate(new Categories());
        }
    }
}