
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace my_wardrobe
{
    public partial class CategoryItemsWindow : Window
    {
        private ObservableCollection<Clothing> allClothes;

        private ObservableCollection<Clothing> categoryClothes =
            new ObservableCollection<Clothing>();

        private string currentSeason;
        private string currentCategory;

        public CategoryItemsWindow(
            ObservableCollection<Clothing> clothes,
            string season,
            string category)
        {
            InitializeComponent();

            allClothes = clothes;
            currentSeason = season;
            currentCategory = category;

            WindowTitle.Text = season.ToUpper() + " — " +
                               category.ToUpper();

            CategoryDescription.Text =
                "Добавляй сюда фотографии: " +
                category.ToLower() + " (" + season.ToLower() + ")";

            // Показываем только вещи выбранной категории
            foreach (Clothing item in allClothes)
            {
                if (item.Season == currentSeason &&
                    item.Category == currentCategory)
                {
                    categoryClothes.Add(item);
                }
            }

            ClothesList.ItemsSource = categoryClothes;

            UpdateEmptyText();
        }

        // Добавление фотографии
        private void AddPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "Выбери фотографию одежды";

            dialog.Filter =
                "Изображения|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                Clothing newClothing = new Clothing();

                newClothing.Name =
                    Path.GetFileNameWithoutExtension(dialog.FileName);

                newClothing.Category = currentCategory;
                newClothing.Season = currentSeason;
                newClothing.ImagePath = dialog.FileName;
                newClothing.Color = "";

                allClothes.Add(newClothing);
                categoryClothes.Add(newClothing);

                UpdateEmptyText();
            }
        }

        // Удаление выбранной фотографии
        private void RemovePhoto_Click(object sender, RoutedEventArgs e)
        {
            Clothing selected =
                ClothesList.SelectedItem as Clothing;

            if (selected == null)
            {
                MessageBox.Show(
                    "Сначала выбери вещь, которую хочешь удалить.",
                    "My Wardrobe",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            allClothes.Remove(selected);
            categoryClothes.Remove(selected);

            UpdateEmptyText();
        }

        // Обновление сообщения о пустом списке
        private void UpdateEmptyText()
        {
            EmptyText.Visibility =
                categoryClothes.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // Закрытие окна
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
