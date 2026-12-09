
using Microsoft.Win32;
using System.Windows;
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
                    new System.Uri(ImagePath));

                ImagePlaceholder.Visibility = Visibility.Collapsed;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название вещи!");
                return;
            }

            if (CategoryComboBox.SelectedItem == null ||
                SeasonComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию и сезон!");
                return;
            }

            ClothingName = NameTextBox.Text;
            Category = ((System.Windows.Controls.ComboBoxItem)
                CategoryComboBox.SelectedItem).Content.ToString();

            Color = ColorTextBox.Text;

            Season = ((System.Windows.Controls.ComboBoxItem)
                SeasonComboBox.SelectedItem).Content.ToString();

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
