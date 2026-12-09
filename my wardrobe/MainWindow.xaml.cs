

using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace my_wardrobe
{
    public partial class MainWindow : Window
    {
        private readonly Random random = new Random();

        private readonly string[] outfits =
        {
            "Нежный повседневный образ ♡",
            "Стильный городской образ ✧",
            "Романтичный весенний образ 🌸",
            "Минималистичный образ 🤍",
            "Уютный образ на каждый день"
        };

        // Список одежды
        public ObservableCollection<Clothing> Clothes { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            Clothes = new ObservableCollection<Clothing>();

            ClothingItemsControl.ItemsSource = Clothes;
        }

        // Изменение температуры
        private void TemperatureSlider_ValueChanged(
            object sender,
            RoutedPropertyChangedEventArgs<double> e)
        {
            if (TemperatureText != null && TemperatureSlider != null)
            {
                int temperature = (int)TemperatureSlider.Value;

                TemperatureText.Text =
                    (temperature > 0 ? "+" : "") +
                    temperature + " °C";
            }
        }

        // Генерация образа
        private void GenerateOutfit_Click(
            object sender,
            RoutedEventArgs e)
        {
            int index = random.Next(outfits.Length);

            OutfitDescription.Text = outfits[index];

            OutfitIcon.Text = "👗";

            MessageBox.Show(
                "Новый образ успешно создан!",
                "My Wardrobe",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // Добавление одежды
        private void AddClothing_Click(
            object sender,
            RoutedEventArgs e)
        {
            AddClothingWindow window = new AddClothingWindow();

            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                Clothing newClothing = new Clothing()
                {
                    Name = window.ClothingName,
                    Category = window.Category,
                    Color = window.Color,
                    Season = window.Season,
                    ImagePath = window.ImagePath
                };

                Clothes.Add(newClothing);

                MessageBox.Show(
                    "Вещь успешно добавлена в гардероб! ♡",
                    "My Wardrobe",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}
