using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Data.Entity;
using System.IO;
using Microsoft.Win32;
using System.Windows.Media.Imaging;

namespace library
{
    public partial class AddEditPage : Page
    {
        private Literature _currentBook = new Literature();
        private bool _isEdit = false;

        public AddEditPage(Literature selectedBook)
        {
            InitializeComponent();

            if (selectedBook != null)
            {
                _currentBook = selectedBook;
                _isEdit = true;
                Title = "Редактирование книги";
            }
            else
            {
                Title = "Добавление новой книги";
                // Значения по умолчанию
                _currentBook.publish_year = DateTime.Now.Year;
                _currentBook.count_copies = 1;
                _currentBook.pages = 100;
                // Очищаем путь к изображению для новой книги
                _currentBook.image = null;
            }

            LoadComboBoxData();
            DataContext = _currentBook;

            // Загружаем изображение при инициализации
            UpdateImageSource();
        }

        private void LoadComboBoxData()
        {
            try
            {
                var context = Gerasimova_BDlibrariesEntities.GetContext();

                // Загрузка авторов
                var authors = context.Authors
                    .OrderBy(a => a.last_name)
                    .ThenBy(a => a.first_name)
                    .ToList();
                AuthorsListBox.ItemsSource = authors;

                // Загрузка категорий
                var categories = context.Categories
                    .OrderBy(c => c.category_name)
                    .ToList();
                CategoryComboBox.ItemsSource = categories;

                // Загрузка издательств
                var publishers = context.Publishers
                    .OrderBy(p => p.publisher_name)
                    .ToList();
                PublisherComboBox.ItemsSource = publishers;

                // Загрузка читальных залов
                var halls = context.ReadingRooms
                    .OrderBy(h => h.hall_name)
                    .ToList();
                HallComboBox.ItemsSource = halls;

                // Если редактирование - загружаем выбранных авторов
                if (_isEdit)
                {
                    LoadSelectedAuthors(context);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void LoadSelectedAuthors(Gerasimova_BDlibrariesEntities context)
        {
            try
            {
                // Загружаем книгу с авторами
                var bookWithAuthors = context.Literature
                    .Include(l => l.Authors)
                    .FirstOrDefault(l => l.id_literature == _currentBook.id_literature);

                if (bookWithAuthors?.Authors != null)
                {
                    foreach (var author in bookWithAuthors.Authors)
                    {
                        var authorInList = AuthorsListBox.Items.Cast<Authors>()
                            .FirstOrDefault(a => a.id_author == author.id_author);
                        if (authorInList != null)
                        {
                            AuthorsListBox.SelectedItems.Add(authorInList);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки авторов: {ex.Message}");
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
{
    StringBuilder errors = new StringBuilder();

    // Валидация (остается без изменений)
    if (string.IsNullOrWhiteSpace(_currentBook.title))
        errors.AppendLine("Укажите название книги");

    if (AuthorsListBox.SelectedItems.Count == 0)
        errors.AppendLine("Выберите хотя бы одного автора");

    if (_currentBook.category <= 0)
        errors.AppendLine("Выберите жанр");

    if (_currentBook.publisher <= 0)
        errors.AppendLine("Выберите издательство");

    if (_currentBook.publish_year < 1000 || _currentBook.publish_year > DateTime.Now.Year)
        errors.AppendLine($"Год издания должен быть между 1000 и {DateTime.Now.Year}");

    if (_currentBook.pages <= 0 || _currentBook.pages > 10000)
        errors.AppendLine("Количество страниц должно быть от 1 до 10000");

    if (_currentBook.count_copies < 0 || _currentBook.count_copies > 1000)
        errors.AppendLine("Количество копий должно быть от 0 до 1000");

    if (_currentBook.hall_id <= 0)
        errors.AppendLine("Выберите читальный зал");

    if (errors.Length > 0)
    {
        MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        return;
    }

    try
    {
        var context = Gerasimova_BDlibrariesEntities.GetContext();

        if (!_isEdit)
        {
            context.Literature.Add(_currentBook);
            context.SaveChanges();
        }
        else
        {
            context.SaveChanges();
        }

        // Сохраняем авторов через SQL
        SaveBookAuthorsWithSQL(context);

        MessageBox.Show("Книга успешно сохранена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

        // Используем новый метод навигации вместо прямого перехода
        if (Manager.MainFrame != null)
        {
            // Очищаем историю навигации
            while (Manager.MainFrame.CanGoBack)
            {
                Manager.MainFrame.RemoveBackEntry();
            }
            
            // Переходим на BookPage без добавления в историю
            Manager.MainFrame.Navigate(new BookPage());
            
            // Скрываем кнопку Back
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.UpdateBackButtonVisibility();
            }
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\nInner: {ex.InnerException?.Message}", "Ошибка",
            MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

        private void SaveBookAuthorsWithSQL(Gerasimova_BDlibrariesEntities context)
        {
            try
            {
                // Удаляем старые связи
                context.Database.ExecuteSqlCommand(
                    "DELETE FROM BookAuthors WHERE book_id = {0}",
                    _currentBook.id_literature);

                // Добавляем новые связи
                foreach (Authors author in AuthorsListBox.SelectedItems)
                {
                    context.Database.ExecuteSqlCommand(
                        "INSERT INTO BookAuthors (book_id, author_id) VALUES ({0}, {1})",
                        _currentBook.id_literature, author.id_author);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения авторов: {ex.Message}");
            }
        }

        private void ChangePictureBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog myOpenFileDialog = new OpenFileDialog();
            myOpenFileDialog.InitialDirectory = @"C:\Users\kseni\Desktop\куросвая\book";
            myOpenFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg;*.bmp)|*.png;*.jpeg;*.jpg;*.bmp|All files (*.*)|*.*";

            if (myOpenFileDialog.ShowDialog() == true)
            {
                // Получаем полный путь к выбранному файлу
                string fullPath = myOpenFileDialog.FileName;

                // Получаем имя файла
                string fileName = System.IO.Path.GetFileName(fullPath);

                // Определяем путь для сохранения в папке проекта
                string projectDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string imagesDirectory = System.IO.Path.Combine(projectDirectory, "BookImages");

                // Создаем директорию, если она не существует
                if (!Directory.Exists(imagesDirectory))
                {
                    Directory.CreateDirectory(imagesDirectory);
                }

                // Формируем полный путь для копии изображения
                string destinationPath = System.IO.Path.Combine(imagesDirectory, fileName);

                try
                {
                    // Копируем файл в папку проекта
                    File.Copy(fullPath, destinationPath, true);

                    // Сохраняем относительный путь
                    _currentBook.image = System.IO.Path.Combine("BookImages", fileName);

                    // Обновляем изображение в интерфейсе
                    UpdateImageSource();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при копировании изображения: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Метод для обновления отображения изображения
        private void UpdateImageSource()
        {
            if (!string.IsNullOrEmpty(_currentBook.image))
            {
                string imagePath = _currentBook.image;

                // Если путь относительный, делаем его абсолютным
                if (!System.IO.Path.IsPathRooted(imagePath))
                {
                    imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath);
                }

                if (File.Exists(imagePath))
                {
                    try
                    {
                        PhotoPathImage.Source = new BitmapImage(new Uri(imagePath, UriKind.Absolute));
                        return;
                    }
                    catch
                    {
                        // Если не удалось загрузить изображение, устанавливаем изображение по умолчанию
                    }
                }
            }

            // Устанавливаем изображение по умолчанию
            SetDefaultImage();
        }



        private void AddAuthorButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Создаем и показываем окно добавления автора
                var authorWindow = new AuthorWindow();
                authorWindow.Owner = Window.GetWindow(this); // Устанавливаем владельца

                if (authorWindow.ShowDialog() == true)
                {
                    // Автор успешно добавлен, обновляем список авторов
                    RefreshAuthorsList();

                    // Автоматически выбираем нового автора
                    var newAuthor = authorWindow.NewAuthor;
                    var authorInList = AuthorsListBox.Items.Cast<Authors>()
                        .FirstOrDefault(a => a.id_author == newAuthor.id_author);

                    if (authorInList != null)
                    {
                        AuthorsListBox.SelectedItems.Add(authorInList);
                    }

                    MessageBox.Show($"Автор {newAuthor.FullName} успешно добавлен и выбран",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении автора: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Метод для обновления списка авторов
        private void RefreshAuthorsList()
        {
            var context = Gerasimova_BDlibrariesEntities.GetContext();

            // Сохраняем текущие выбранные авторы
            var selectedAuthors = AuthorsListBox.SelectedItems.Cast<Authors>().ToList();

            // Перезагружаем список авторов
            var authors = context.Authors
                .OrderBy(a => a.last_name)
                .ThenBy(a => a.first_name)
                .ToList();

            AuthorsListBox.ItemsSource = authors;

            // Восстанавливаем выбранных авторов
            foreach (var author in selectedAuthors)
            {
                var authorInList = authors.FirstOrDefault(a => a.id_author == author.id_author);
                if (authorInList != null)
                {
                    AuthorsListBox.SelectedItems.Add(authorInList);
                }
            }
        }



        // Метод для установки изображения по умолчанию
        private void SetDefaultImage()
        {
            string defaultImagePath = @"C:\Users\kseni\Desktop\куросвая\book\picture.png";
            if (File.Exists(defaultImagePath))
            {
                try
                {
                    PhotoPathImage.Source = new BitmapImage(new Uri(defaultImagePath, UriKind.Absolute));
                }
                catch
                {
                    PhotoPathImage.Source = null;
                }
            }
            else
            {
                PhotoPathImage.Source = null;
            }
        }
    }
}