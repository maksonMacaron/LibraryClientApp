using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace LibraryClient
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<BookItem> _books = new();

        private int _nextBookId = 1;

        public MainWindow(string login, string role)
        {
            InitializeComponent();

            CurrentUserTextBlock.Text = login;
            CurrentRoleTextBlock.Text = role;

            LoadBookStatuses();
            LoadDemoBooks();

            dgBooks.ItemsSource = _books;
        }

        private void LoadBookStatuses()
        {
            cbBookStatus.ItemsSource =
                Enum.GetValues(typeof(BookStatus));

            cbBookStatus.SelectedIndex = 0;
        }

        private void LoadDemoBooks()
        {
            _books.Add(new BookItem
            {
                Id = _nextBookId++,
                Title = "Мастер и Маргарита",
                Author = "М. А. Булгаков",
                Isbn = "978-5-17-090183-5",
                PublicationYear = 2022,
                InventoryNumber = "КН-0001",
                Status = BookStatus.Доступна
            });

            _books.Add(new BookItem
            {
                Id = _nextBookId++,
                Title = "Преступление и наказание",
                Author = "Ф. М. Достоевский",
                Isbn = "978-5-04-116672-1",
                PublicationYear = 2021,
                InventoryNumber = "КН-0002",
                Status = BookStatus.Выдана
            });

            _books.Add(new BookItem
            {
                Id = _nextBookId++,
                Title = "Война и мир",
                Author = "Л. Н. Толстой",
                Isbn = "978-5-17-148298-2",
                PublicationYear = 2023,
                InventoryNumber = "КН-0003",
                Status = BookStatus.Забронирована
            });
        }

        private void bAddBook_Click(
            object sender,
            RoutedEventArgs e)
        {
            string title = tbBookTitle.Text.Trim();
            string author = tbBookAuthor.Text.Trim();
            string isbn = tbBookIsbn.Text.Trim();
            string inventoryNumber = tbInventoryNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show(
                    "Введите название книги.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show(
                    "Введите автора книги.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (!int.TryParse(
                    tbPublicationYear.Text,
                    out int publicationYear))
            {
                MessageBox.Show(
                    "Год издания должен быть целым числом.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            int currentYear = DateTime.Now.Year;

            if (publicationYear < 1000 ||
                publicationYear > currentYear)
            {
                MessageBox.Show(
                    "Укажите корректный год издания.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(inventoryNumber))
            {
                MessageBox.Show(
                    "Введите инвентарный номер.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            bool inventoryNumberExists = _books.Any(book =>
                string.Equals(
                    book.InventoryNumber,
                    inventoryNumber,
                    StringComparison.OrdinalIgnoreCase));

            if (inventoryNumberExists)
            {
                MessageBox.Show(
                    "Книга с таким инвентарным номером уже существует.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            var book = new BookItem
            {
                Id = _nextBookId++,
                Title = title,
                Author = author,
                Isbn = isbn,
                PublicationYear = publicationYear,
                InventoryNumber = inventoryNumber,
                Status = (BookStatus)cbBookStatus.SelectedItem
            };

            _books.Add(book);

            ClearBookFields();

            MessageBox.Show(
                "Книга успешно добавлена.",
                "Информационная система библиотеки",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void bDeleteBook_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (dgBooks.SelectedItem is not BookItem selectedBook)
            {
                MessageBox.Show(
                    "Выберите книгу для удаления.",
                    "Удаление книги",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Удалить книгу «{selectedBook.Title}»?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _books.Remove(selectedBook);
            }
        }

        private void bSearch_Click(
            object sender,
            RoutedEventArgs e)
        {
            string searchText = tbSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgBooks.ItemsSource = _books;
                return;
            }

            var result = _books
                .Where(book =>
                    book.Title.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase)
                    || book.Author.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase)
                    || book.Isbn.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            dgBooks.ItemsSource = result;
        }

        private void bShowAll_Click(
            object sender,
            RoutedEventArgs e)
        {
            tbSearch.Clear();
            dgBooks.ItemsSource = _books;
        }

        private void bClear_Click(
            object sender,
            RoutedEventArgs e)
        {
            ClearBookFields();
        }

        private void ClearBookFields()
        {
            tbBookTitle.Clear();
            tbBookAuthor.Clear();
            tbBookIsbn.Clear();
            tbPublicationYear.Clear();
            tbInventoryNumber.Clear();

            cbBookStatus.SelectedIndex = 0;

            tbBookTitle.Focus();
        }

        private void LogoutButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();

            Close();
        }
    }
}