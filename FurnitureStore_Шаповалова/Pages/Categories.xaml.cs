using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using FurnitureStore_Шаповалова.Classes;

namespace FurnitureStore_Шаповалова.Pages
{
    public partial class Categories : Page
    {
        public List<Category> categories = new List<Category>();

        public Categories()
        {
            InitializeComponent();

            categories.Add(new Category("Все"));
            categories.Add(new Category("Спальня"));
            categories.Add(new Category("Кухня"));
            categories.Add(new Category("Гостиная"));

            LoadCategories();
        }

        public void LoadCategories()
        {
            parent.Children.Clear();
            foreach (var category in categories)
            {
                var btn = new Button
                {
                    Content = category.Name,
                    Height = 40,
                    Margin = new Thickness(0, 0, 0, 10),
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Background = System.Windows.Media.Brushes.White,
                    Foreground = System.Windows.Media.Brushes.Black,
                    Tag = category.Name
                };
                btn.Click += CategoryButton_Click;
                parent.Children.Add(btn);
            }
        }

        private void CategoryButton_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            string categoryName = btn.Tag.ToString();
            var mainPage = new Main(categoryName);

            var window = Window.GetWindow(this);
            var frame = window?.FindName("frame") as Frame;
            if (frame != null)
            {
                frame.Navigate(mainPage);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            var frame = window?.FindName("frame") as Frame;
            frame?.Navigate(new Main());
        }
    }
}