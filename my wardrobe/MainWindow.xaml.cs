
using System;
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

        public MainWindow()
        {
            InitializeComponent();
        }

        // Изменение температуры
        private void TemperatureSlider_ValueChanged(
            object sender,
            RoutedPropertyChangedEventArgs<double> e)
        {
            if (TemperatureText != null)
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
            MessageBox.Show(
                "Здесь будет открываться окно добавления одежды.",
                "Мой гардероб",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
