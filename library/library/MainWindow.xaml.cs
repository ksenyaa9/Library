using System;
using System.Windows;
using System.Windows.Controls;

namespace library
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new BookPage());
            Manager.MainFrame = MainFrame;
            UpdateBackButtonVisibility();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        private void MainFrame_ContentRendered(object sender, EventArgs e)
        {
            UpdateBackButtonVisibility();
        }

        // ИЗМЕНИТЕ НА PUBLIC вместо private
        public void UpdateBackButtonVisibility()
        {
            // Показываем кнопку "Back" только если это НЕ главная страница (BookPage)
            if (MainFrame.Content is BookPage)
            {
                BtnBack.Visibility = Visibility.Collapsed;
            }
            else
            {
                BtnBack.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}