using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace library
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string imagePath = value as string;

            if (string.IsNullOrEmpty(imagePath))
            {
                return GetDefaultImage();
            }

            try
            {
                // Если путь относительный, делаем его абсолютным
                if (!Path.IsPathRooted(imagePath))
                {
                    string projectDirectory = AppDomain.CurrentDomain.BaseDirectory;
                    imagePath = Path.Combine(projectDirectory, imagePath);
                }

                if (File.Exists(imagePath))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                    bitmap.EndInit();
                    return bitmap;
                }
                else
                {
                    return GetDefaultImage();
                }
            }
            catch
            {
                return GetDefaultImage();
            }
        }

        private BitmapImage GetDefaultImage()
        {
            string defaultImagePath = @"C:\Users\kseni\Desktop\куросвая\book\picture.png";

            if (File.Exists(defaultImagePath))
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(defaultImagePath, UriKind.Absolute);
                    bitmap.EndInit();
                    return bitmap;
                }
                catch
                {
                    return null;
                }
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}