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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.Entity;

namespace library
{
    /// <summary>
    /// Логика взаимодействия для BookPage.xaml
    /// </summary>
    public partial class BookPage : Page
    {
        int CountRecords;
        int CountPage;
        int CurrentPage = 0;

        List<Literature> CurrentPageList = new List<Literature>();
        List<Literature> TableList;

        public BookPage()
        {
            InitializeComponent();

            // Загружаем данные с явным включением авторов
            var currentServices = Gerasimova_BDlibrariesEntities.GetContext()
                .Literature
                .Include(l => l.Authors)           // Включаем авторов
                .Include(l => l.Publishers)
                .Include(l => l.Categories)
                .ToList();

            ServiceListView.ItemsSource = currentServices;
            TableList = currentServices;

            // Загружаем список издательств
            LoadPublishers();

            ComboType.SelectedIndex = 0;
            UpdateServices();
        }

        // Загрузка издательств в ComboBox
        private void LoadPublishers()
        {
            var publishers = Gerasimova_BDlibrariesEntities.GetContext()
                .Publishers
                .OrderBy(p => p.publisher_name)
                .ToList();

            // Добавляем элемент "Все" в начало
            publishers.Insert(0, new Publishers
            {
                id_publisher = 0,
                publisher_name = "Все"
            });

            ComboPubl.ItemsSource = publishers;
            ComboPubl.DisplayMemberPath = "publisher_name";
            ComboPubl.SelectedValuePath = "id_publisher";
            ComboPubl.SelectedIndex = 0;
        }

        private void UpdateServices()
        {
            var context = Gerasimova_BDlibrariesEntities.GetContext();

            var currentClient = context.Literature
                .Include(l => l.Authors) // Используем существующее свойство Authors
                .Include(l => l.Publishers)
                .Include(l => l.Categories)
                .ToList();

            // Отладочная информация
            foreach (var book in currentClient)
            {
                System.Diagnostics.Debug.WriteLine($"Книга: {book.title}, Авторов: {book.Authors?.Count}");
                if (book.Authors != null)
                {
                    foreach (var author in book.Authors)
                    {
                        System.Diagnostics.Debug.WriteLine($"  Автор: {author.last_name} {author.first_name}");
                    }
                }
            }

            // Остальной код фильтрации и сортировки...
            string searchText = TBoxSearch.Text?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                currentClient = currentClient.Where(p =>
                    // Поиск по названию книги (регистронезависимый)
                    (p.title != null && p.title.ToLower().Contains(searchText)) ||

                    // Поиск по авторам
                    (p.Authors != null && p.Authors.Any(a =>
                        (a.last_name != null && a.last_name.ToLower().Contains(searchText)) ||
                        (a.first_name != null && a.first_name.ToLower().Contains(searchText)) ||
                        (a.patronymic != null && a.patronymic.ToLower().Contains(searchText))
                    ))
                ).ToList();
            }

            // Фильтрация по издательству
            if (ComboPubl.SelectedIndex > 0 && ComboPubl.SelectedValue != null)
            {
                int selectedPublisherId = (int)ComboPubl.SelectedValue;
                currentClient = currentClient
                    .Where(p => p.publisher == selectedPublisherId)
                    .ToList();
            }

            // Сортировка
            switch (ComboType.SelectedIndex)
            {
                case 0: // нет сортировки
                    break;
                case 1: // по названию от а до я
                    currentClient = currentClient.OrderBy(p => p.title).ToList();
                    break;
                case 2: // по фамилии от а до я
                    currentClient = currentClient.OrderBy(p => GetFirstAuthorLastName(p)).ToList();
                    break;
                case 3: // по количеству страниц
                    currentClient = currentClient.OrderBy(p => p.pages).ToList();
                    break;
            }

            ServiceListView.ItemsSource = currentClient;
            TableList = currentClient;

            ChagePage(0, 0);
        }

        // Обновленный метод для получения фамилии первого автора
        // Метод для получения фамилии первого автора
        private string GetFirstAuthorLastName(Literature literature)
        {
            if (literature.Authors != null && literature.Authors.Any())
            {
                var firstAuthor = literature.Authors.First();
                return firstAuthor.last_name ?? "";
            }
            return "";
        }


        private void ChagePage(int direction, int? selectedPage)
        {

            CurrentPageList.Clear();
            CountRecords = TableList.Count;

            if (CountRecords % 10 > 0)
            {
                CountPage = CountRecords / 10 + 1;
            }
            else
            {
                CountPage = CountRecords / 10;
            }

            Boolean Ifupdate = true;

            int min;

            if (selectedPage.HasValue)
            {
                if (selectedPage >= 0 && selectedPage <= CountPage)
                {
                    CurrentPage = (int)selectedPage;
                    min = CurrentPage * 10 + 10 < CountRecords ? CurrentPage * 10 + 10 : CountRecords;
                    for (int i = CurrentPage * 10; i < min; i++)
                    {
                        CurrentPageList.Add(TableList[i]);
                    }
                }
            }
            else
            {
                switch (direction)
                {
                    case 1:
                        if (CurrentPage > 0)
                        {
                            CurrentPage--;
                            min = CurrentPage * 10 + 10 < CountRecords ? CurrentPage * 10 + 10 : CountRecords;
                            for (int i = CurrentPage * 10; i < min; i++)
                            {
                                CurrentPageList.Add(TableList[i]);
                            }
                        }
                        else
                        {
                            Ifupdate = false;
                        }
                        break;

                    case 2:
                        if (CurrentPage < CountPage - 1)
                        {
                            CurrentPage++;
                            min = CurrentPage * 10 + 10 < CountRecords ? CurrentPage * 10 + 10 : CountRecords;
                            for (int i = CurrentPage * 10; i < min; i++)
                            {
                                CurrentPageList.Add(TableList[i]);
                            }
                        }
                        else
                        {
                            Ifupdate = false;
                        }
                        break;

                }
            }


            if (Ifupdate)
            {
                PageListBox.Items.Clear();
                for (int i = 1; i <= CountPage; i++)
                {
                    PageListBox.Items.Add(i);
                }
                PageListBox.SelectedIndex = CurrentPage;

                min = CurrentPage * 10 + 10 < CountRecords ? CurrentPage * 10 + 10 : CountRecords;
                TBCount.Text = min.ToString();
                TBAllRecords.Text = " из " + CountRecords.ToString();

                ServiceListView.ItemsSource = CurrentPageList;

                ServiceListView.Items.Refresh();
            }


        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));

        }
        private void TBoxSearch_DataContextChanged_1(object sender, DependencyPropertyChangedEventArgs e)
        {
            UpdateServices();

        }

        private void ComboType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateServices();

        }




        
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage((sender as Button).DataContext as Literature));
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                Gerasimova_BDlibrariesEntities.GetContext().ChangeTracker.Entries().ToList().ForEach(p => p.Reload());

                // Перезагружаем данные с авторами
                var currentServices = Gerasimova_BDlibrariesEntities.GetContext()
                    .Literature
                    .Include(l => l.Authors) // Используем Authors вместо BookAuthors
                    .Include(l => l.Publishers)
                    .Include(l => l.Categories)
                    .ToList();

                ServiceListView.ItemsSource = currentServices;
                UpdateServices();
            }
        }


        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var currentBook = (sender as Button).DataContext as Literature;

            if (currentBook == null)
            {
                MessageBox.Show("Ошибка: книга не найдена.");
                return;
            }

            try
            {
                // Проверка года издания - нельзя удалять книги 2025 года и новее
                if (currentBook.publish_year >= 2025)
                {
                    MessageBox.Show($"Невозможно удалить книгу, изданную в {currentBook.publish_year} году или позже. " +
                                   "Удаление разрешено только для книг, изданных до 2025 года.",
                                   "Ограничение на удаление",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Используем новый контекст для проверки активных выдач
                using (var checkContext = new Gerasimova_BDlibrariesEntities())
                {
                    // Проверка активных выдач (книги, которые еще не возвращены)
                    var activeLoans = checkContext.BookLoans
                        .Where(bl => bl.book_id == currentBook.id_literature
                                && bl.return_date > DateTime.Now)
                        .ToList();

                    if (activeLoans.Any())
                    {
                        var readers = activeLoans
                            .Select(al => $"{al.Readers.last_name} {al.Readers.first_name}")
                            .Distinct()
                            .ToList();
                        var readerList = string.Join(", ", readers);

                        var maxReturnDate = activeLoans.Max(al => al.return_date);

                        MessageBox.Show($"Невозможно удалить книгу, так как она сейчас выдана читателю(ям): {readerList}. " +
                                       $"Ожидаемая дата возврата: {maxReturnDate:dd.MM.yyyy}");
                        return;
                    }
                }

                if (MessageBox.Show("Вы точно хотите выполнить удаление? Это также удалит всю историю выдач этой книги.", "Внимание!",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                {
                    return;
                }

                // Используем новый контекст для удаления через SQL
                using (var deleteContext = new Gerasimova_BDlibrariesEntities())
                {
                    // ВАЖНО: Сначала удаляем ВСЕ записи о выдаче этой книги
                    deleteContext.Database.ExecuteSqlCommand(
                        "DELETE FROM BookLoans WHERE book_id = {0}",
                        currentBook.id_literature);

                    // Затем удаляем связи с авторами
                    deleteContext.Database.ExecuteSqlCommand(
                        "DELETE FROM BookAuthors WHERE book_id = {0}",
                        currentBook.id_literature);

                    // И только потом удаляем саму книгу
                    deleteContext.Database.ExecuteSqlCommand(
                        "DELETE FROM Literature WHERE id_literature = {0}",
                        currentBook.id_literature);
                }

                // Обновляем список книг
                UpdateServices();
                MessageBox.Show("Книга успешно удалена.");
            }
            catch (Exception ex)
            {
                // Более детальный анализ ошибки
                string errorMessage = $"Ошибка при удалении: {ex.Message}";

                if (ex.InnerException != null)
                {
                    errorMessage += $"\n\nInner: {ex.InnerException.Message}";
                }

                MessageBox.Show(errorMessage);
            }
        }


        private void LeftDirButton_Click(object sender, RoutedEventArgs e)
        {
            ChagePage(1, null);

        }

        private void RightDirButton_Click(object sender, RoutedEventArgs e)
        {
            ChagePage(2, null);

        }

        private void PageListBox_MouseUp(object sender, MouseButtonEventArgs e)
        {
            ChagePage(0, Convert.ToInt32(PageListBox.SelectedItem.ToString()) - 1);


        }


        private void ComboPubl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateServices();
        }

        

        private void TBoxSearch_TextChanged_1(object sender, TextChangedEventArgs e)
        {
            UpdateServices();
        }
    }
        

}
