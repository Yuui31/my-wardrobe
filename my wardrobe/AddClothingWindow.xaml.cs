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

        // Выбор фотографии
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

        // Добавление одежды
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            // Получаем выбранную категорию
            ComboBoxItem categoryItem =
                CategoryComboBox.SelectedItem as ComboBoxItem;

            // Получаем выбранный сезон
            ComboBoxItem seasonItem =
                SeasonComboBox.SelectedItem as ComboBoxItem;

            // Проверяем название
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название вещи!");
                return;
            }

            // Проверяем категорию
            if (categoryItem == null)
            {
                MessageBox.Show("Выберите категорию!");
                return;
            }

            // Проверяем сезон
            if (seasonItem == null)
            {
                MessageBox.Show("Выберите сезон!");
                return;
            }

            // Сохраняем данные
            ClothingName = NameTextBox.Text.Trim();

            Category = categoryItem.Content.ToString();

            Color = ColorTextBox.Text.Trim();

            Season = seasonItem.Content.ToString();

            // Закрываем окно с успешным результатом
            DialogResult = true;
        }

        // Отмена
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
