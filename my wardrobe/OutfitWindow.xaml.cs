
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace my_wardrobe
{
    public partial class OutfitWindow : Window
    {
        public OutfitWindow(
            Clothing upper,
            Clothing light,
            Clothing bottom,
            Clothing shoes,
            Clothing head,
            Clothing hands,
            Clothing neck,
            Clothing legs)
        {
            InitializeComponent();

            SetPhoto(ImgUpper, upper);
            SetPhoto(ImgLight, light);
            SetPhoto(ImgBottom, bottom);
            SetPhoto(ImgShoes, shoes);

            SetPhoto(ImgHead, head);
            SetPhoto(ImgHands, hands);
            SetPhoto(ImgNeck, neck);
            SetPhoto(ImgLegs, legs);
        }

        private void SetPhoto(Image image, Clothing clothing)
        {
            // Если вещь не добавлена, оставляем место пустым
            if (clothing == null ||
                string.IsNullOrWhiteSpace(clothing.ImagePath))
            {
                return;
            }

            try
            {
                BitmapImage bitmap = new BitmapImage();

                bitmap.BeginInit();
                bitmap.UriSource =
                    new Uri(clothing.ImagePath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                image.Source = bitmap;
            }
            catch
            {
                // Если фотография недоступна, место останется пустым
                image.Source = null;
            }
        }
    }
}
