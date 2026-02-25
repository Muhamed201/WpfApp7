using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using WpfApp7.Data;
using WpfApp7.Models;

namespace WpfApp7
{
    public partial class MainWindow : Window
    {
        private LibraryContext _context = new LibraryContext();

        public MainWindow()
        {
            InitializeComponent();
            _context.Database.EnsureCreated();
            LoadData();
        }

        private void LoadData()
        {
            BooksDataGrid.ItemsSource = _context.Books.Include(b => b.Author).Include(b => b.Genre).ToList();
            CmbGenreFilter.ItemsSource = _context.Genres.ToList();
            CmbGenreFilter.DisplayMemberPath = "Name";
            CmbAuthorFilter.ItemsSource = _context.Authors.ToList();
            CmbAuthorFilter.DisplayMemberPath = "LastName";
        }

        private void ApplyFilters()
        {
            // 1. Загружаем все книги из БД (или используем .ToList() для выполнения запроса)
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsEnumerable(); // Переключаемся на LINQ to Objects (работа в памяти)

            // 2. Применяем фильтры
            if (CmbGenreFilter.SelectedItem is Genre g)
                query = query.Where(b => b.GenreId == g.Id);

            if (CmbAuthorFilter.SelectedItem is Author a)
                query = query.Where(b => b.AuthorId == a.Id);

            // 3. Улучшенный поиск по кириллице
            if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                string searchText = SearchTextBox.Text.ToLower();
                query = query.Where(b => b.Title != null && b.Title.ToLower().Contains(searchText));
            }

            BooksDataGrid.ItemsSource = query.ToList();
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var newBook = new Book();
            if (new BookWindow(newBook).ShowDialog() == true)
            {
                _context.Books.Add(newBook);
                _context.SaveChanges();
                LoadData();
            }
        }

        private void AddAuthor_Click(object sender, RoutedEventArgs e)
        {
            var newAuthor = new Author();
            if (new AuthorWindow(newAuthor).ShowDialog() == true)
            {
                _context.Authors.Add(newAuthor);
                _context.SaveChanges();
                LoadData();
            }
        }

        private void AddGenre_Click(object sender, RoutedEventArgs e)
        {
            var newGenre = new Genre();
            if (new GenreWindow(newGenre).ShowDialog() == true)
            {
                _context.Genres.Add(newGenre);
                _context.SaveChanges();
                LoadData();
            }
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is Book b && new BookWindow(b).ShowDialog() == true)
            {
                _context.SaveChanges();
                BooksDataGrid.Items.Refresh();
            }
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is Book b && MessageBox.Show("Удалить?", "", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Books.Remove(b);
                _context.SaveChanges();
                LoadData();
            }
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
    }
}