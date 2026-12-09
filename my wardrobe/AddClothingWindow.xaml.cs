

using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace my_wardrobe
{
    public partial class AddClothingWindow : Window
    {
        public string ClothingName { get; private set; }
        public string Category { get; private set; }
        public string Color { get; private set; }
        public string Season { get; private set; }
        public string ImagePath { get; private set; }

        public AddClothingWindow()
        {
            InitializeComponent();
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                ImagePath = dialog.FileName;

                ClothingImage.Source = new BitmapImage(
                    new Uri(ImagePath));

                ImagePlaceholder.Visibility = Visibility.Collapsed;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string category = CategoryComboBox.Text.Trim();
            string color = ColorTextBox.Text.Trim();
            string season = SeasonComboBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название вещи!");
                return;
            }

            if (string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show("Выберите категорию!");
                return;
            }

            if (string.IsNullOrWhiteSpace(season))
            {
                MessageBox.Show("Выберите сезон!");
                return;
            }

            ClothingName = name;
            Category = category;
            Color = color;
            Season = season;

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
