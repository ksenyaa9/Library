using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace library
{

    public partial class AuthorWindow : Window
    {
        public Authors NewAuthor { get; private set; }

        public AuthorWindow()
        {
            InitializeComponent();
            NewAuthor = new Authors();
            BirthDatePicker.SelectedDate = DateTime.Now.AddYears(-30); // значение по умолчанию

            // Подписываемся на события PreviewTextInput для всех текстовых полей ФИО
            LastNameTextBox.PreviewTextInput += TextBox_PreviewTextInput;
            FirstNameTextBox.PreviewTextInput += TextBox_PreviewTextInput;
            PatronymicTextBox.PreviewTextInput += TextBox_PreviewTextInput;
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (e.Text.Any(char.IsDigit))
            {
                e.Handled = true; 
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Введите фамилию автора", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                MessageBox.Show("Введите имя автора", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                // Создаем нового автора
                NewAuthor.last_name = LastNameTextBox.Text.Trim();
                NewAuthor.first_name = FirstNameTextBox.Text.Trim();
                NewAuthor.patronymic = string.IsNullOrWhiteSpace(PatronymicTextBox.Text) ?
                                      null : PatronymicTextBox.Text.Trim();
                NewAuthor.birth = BirthDatePicker.SelectedDate;

                var context = Gerasimova_BDlibrariesEntities.GetContext();
                context.Authors.Add(NewAuthor);
                context.SaveChanges();

                MessageBox.Show("Автор успешно добавлен", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении автора: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}