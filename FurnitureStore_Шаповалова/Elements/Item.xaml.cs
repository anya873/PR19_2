using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace FurnitureStore_Шаповалова.Elements
{
    public partial class Item : UserControl
    {
        private Classes.Item _item;

        public Item(Classes.Item item)
        {
            InitializeComponent();
            _item = item;
            if (item != null)
            {
                if (File.Exists(Directory.GetCurrentDirectory() + "/Images/Items/" + item.src))
                {
                    image.Source = new BitmapImage(new Uri(Directory.GetCurrentDirectory()
                        + "/Images/Items/" + item.src));
                }
                else
                {
                    image.Source = new BitmapImage(new Uri(System.IO.Directory.GetCurrentDirectory()
                        + "/Images/Items/placeholder.jpg"));
                }
                price.Content = item.price + " р.";
                name.Content = item.name;ж
            }
        }

        private void btnMinus_Click(object sender, RoutedEventArgs e)
        {
            int n = 0;
            int.TryParse(tbCount.Text, out n);
            if (n > 0) tbCount.Text = (n - 1).ToString();
        }

        private void btnPlus_Click(object sender, RoutedEventArgs e)
        {
            int n = 0;
            int.TryParse(tbCount.Text, out n);
            tbCount.Text = (n + 1).ToString();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            int n = 0;
            int.TryParse(tbCount.Text, out n);
            if (n <= 0)
            {
                MessageBox.Show("Укажите количество");
                return;
            }

            Classes.Korzina.Add(_item, n);
            tbCount.Text = "0";

            var window = Window.GetWindow(this);
            var frame = window?.FindName("frame") as Frame;
            var page = frame?.Content as Pages.Main;
            page?.UpdateCartButton();
        }
    }
}