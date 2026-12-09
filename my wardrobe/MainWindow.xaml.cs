
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace my_wardrobe
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Clothing> Clothes =
            new ObservableCollection<Clothing>();

        public MainWindow()
        {
            InitializeComponent();
        }

        // Переход на экран гардероба
        private void OpenWardrobe_Click(object sender, RoutedEventArgs e)
        {
            StartScreen.Visibility = Visibility.Collapsed;
            SelectionScreen.Visibility = Visibility.Visible;
        }

        // Возвращение на главный экран
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            SelectionScreen.Visibility = Visibility.Collapsed;
            StartScreen.Visibility = Visibility.Visible;
        }

        // Открытие категории одежды или аксессуаров
        private void OpenCategory_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null || button.Tag == null)
                return;

            string[] parts = button.Tag.ToString().Split('|');

            if (parts.Length != 2)
                return;

            string season = parts[0];
            string category = parts[1];

            CategoryItemsWindow window =
                new CategoryItemsWindow(Clothes, season, category);

            window.Owner = this;
            window.ShowDialog();
        }

        // Генерация образа (пока заглушка)
        private void GenerateOutfit_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Твой гардероб готов к созданию образов! ♡",
                "My Wardrobe",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
