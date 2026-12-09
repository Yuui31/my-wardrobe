

using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;

namespace my_wardrobe
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Clothing> Clothes =
            new ObservableCollection<Clothing>();

        private string selectedSeason = null;

        private Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private Brush GetHoverColor(string season)
        {
            switch (season)
            {
                case "Зима":
                    return new SolidColorBrush(Color.FromRgb(185, 237, 245));
                case "Весна":
                    return new SolidColorBrush(Color.FromRgb(245, 196, 220));
                case "Осень":
                    return new SolidColorBrush(Color.FromRgb(248, 235, 175));
                case "Лето":
                    return new SolidColorBrush(Color.FromRgb(197, 233, 185));
                default:
                    return Brushes.Transparent;
            }
        }

        private Brush GetSelectedColor(string season)
        {
            switch (season)
            {
                case "Зима":
                    return new SolidColorBrush(Color.FromRgb(112, 208, 225));
                case "Весна":
                    return new SolidColorBrush(Color.FromRgb(224, 126, 175));
                case "Осень":
                    return new SolidColorBrush(Color.FromRgb(231, 210, 105));
                case "Лето":
                    return new SolidColorBrush(Color.FromRgb(116, 190, 92));
                default:
                    return Brushes.Transparent;
            }
        }

        private void SeasonColumn_MouseEnter(object sender, MouseEventArgs e)
        {
            StackPanel column = sender as StackPanel;
            if (column == null) return;

            string season = column.Tag.ToString();

            if (selectedSeason != season)
                column.Background = GetHoverColor(season);
        }

        private void SeasonColumn_MouseLeave(object sender, MouseEventArgs e)
        {
            StackPanel column = sender as StackPanel;
            if (column == null) return;

            string season = column.Tag.ToString();

            if (selectedSeason == season)
                column.Background = GetSelectedColor(season);
            else
                column.Background = Brushes.Transparent;
        }

        private void Season_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button == null) return;

            string season = button.Tag.ToString();
            StackPanel clickedColumn = button.Parent as StackPanel;

            if (clickedColumn == null) return;

            if (selectedSeason == season)
            {
                selectedSeason = null;

                if (clickedColumn.IsMouseOver)
                    clickedColumn.Background = GetHoverColor(season);
                else
                    clickedColumn.Background = Brushes.Transparent;

                return;
            }

            foreach (UIElement element in
                FindVisualChildren<StackPanel>(SelectionScreen))
            {
                StackPanel column = element as StackPanel;

                if (column.Tag != null)
                {
                    string columnSeason = column.Tag.ToString();

                    if (columnSeason == "Зима" ||
                        columnSeason == "Весна" ||
                        columnSeason == "Осень" ||
                        columnSeason == "Лето")
                    {
                        column.Background = Brushes.Transparent;
                    }
                }
            }

            selectedSeason = season;
            clickedColumn.Background = GetSelectedColor(season);
        }

        private System.Collections.Generic.IEnumerable<T>
            FindVisualChildren<T>(DependencyObject parent)
            where T : DependencyObject
        {
            if (parent == null) yield break;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);

                if (child is T)
                    yield return (T)child;

                foreach (T descendant in FindVisualChildren<T>(child))
                    yield return descendant;
            }
        }

        private void OpenWardrobe_Click(object sender, RoutedEventArgs e)
        {
            StartScreen.Visibility = Visibility.Collapsed;
            SelectionScreen.Visibility = Visibility.Visible;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            SelectionScreen.Visibility = Visibility.Collapsed;
            StartScreen.Visibility = Visibility.Visible;
        }

        private void OpenCategory_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null || button.Tag == null) return;

            string[] parts = button.Tag.ToString().Split('|');

            if (parts.Length != 2) return;

            string season = parts[0];
            string category = parts[1];

            CategoryItemsWindow window =
                new CategoryItemsWindow(Clothes, season, category);

            window.Owner = this;
            window.ShowDialog();
        }

        // ПОЛУЧЕНИЕ СЛУЧАЙНОЙ ВЕЩИ ИЗ КАТЕГОРИИ
        private Clothing GetRandomClothing(string season, string category)
        {
            Clothing[] available = Clothes
                .Where(item =>
                    item.Season == season &&
                    item.Category == category)
                .ToArray();

            if (available.Length == 0)
                return null;

            return available[random.Next(available.Length)];
        }

        // ПОДБОР СЛУЧАЙНОГО ОБРАЗА
        private void GenerateOutfit_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSeason == null)
            {
                MessageBox.Show(
                    "Сначала выбери время года!",
                    "My Wardrobe",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            // ОДЕЖДА ВЫБРАННОГО СЕЗОНА
            Clothing upper = GetRandomClothing(selectedSeason, "Верх");

            Clothing light = GetRandomClothing(
                selectedSeason, "Лёгкая одежда");

            Clothing bottom = GetRandomClothing(selectedSeason, "Низ");

            Clothing shoes = GetRandomClothing(
                selectedSeason, "Обувь");

            // АКСЕССУАРЫ
            Clothing head = GetRandomClothing(
                "Аксессуары", "Для головы");

            Clothing hands = GetRandomClothing(
                "Аксессуары", "Для рук");

            Clothing neck = GetRandomClothing(
                "Аксессуары", "Для шеи");

            Clothing legs = GetRandomClothing(
                "Аксессуары", "Для ног");

            // ПРОВЕРЯЕМ, ЕСТЬ ЛИ ХОТЯ БЫ ОДНА ВЕЩЬ
            if (upper == null &&
                light == null &&
                bottom == null &&
                shoes == null &&
                head == null &&
                hands == null &&
                neck == null &&
                legs == null)
            {
                MessageBox.Show(
                    "В твоём гардеробе пока нет вещей для этого образа. " +
                    "Сначала добавь фотографии!",
                    "My Wardrobe",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            // ОТКРЫВАЕМ ОКНО С ФОТОГРАФИЯМИ
            OutfitWindow window = new OutfitWindow(
                upper,
                light,
                bottom,
                shoes,
                head,
                hands,
                neck,
                legs);

            window.Owner = this;
            window.ShowDialog();
        }
    }
}
