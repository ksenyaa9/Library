using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace library
{
    public static class Manager
    {
        public static Frame MainFrame { get; set; }

        public static void NavigateToBookPage()
        {
            if (MainFrame != null)
            {
                // Очищаем историю навигации при переходе на главную страницу
                while (MainFrame.CanGoBack)
                {
                    MainFrame.RemoveBackEntry();
                }

                MainFrame.Navigate(new BookPage());
            }
        }
    }
}