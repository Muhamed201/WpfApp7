using System;
using System.Linq;
using System.Windows;
using WpfApp7.Models;
using WpfApp7.Data;

namespace WpfApp7
{
    public partial class BookWindow : Window
    {
        private Book _book;
        private LibraryContext _context = new LibraryContext();

        public BookWindow(Book book)
        {
            InitializeComponent();
            _book = book;

            // Заполняем списки выбора
            CmbAuthor.ItemsSource = _context.Authors.ToList();
            CmbAuthor.DisplayMemberPath = "LastName";
            CmbGenre.ItemsSource = _context.Genres.ToList();
            CmbGenre.DisplayMemberPath = "Name";

            // Заполняем поля, если редактируем
            TxtTitle.Text = _book.Title;
            TxtYear.Text = _book.PublishYear.ToString();
            TxtISBN.Text = _book.ISBN; // Присваиваем значение из модели

            if (_book.AuthorId != 0) CmbAuthor.SelectedValue = _book.AuthorId;
            if (_book.GenreId != 0) CmbGenre.SelectedValue = _book.GenreId;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _book.Title = TxtTitle.Text;
                _book.PublishYear = int.Parse(TxtYear.Text);
                _book.ISBN = TxtISBN.Text; // Обязательно сохраняем ISBN
                _book.AuthorId = (CmbAuthor.SelectedItem as Author).Id;
                _book.GenreId = (CmbGenre.SelectedItem as Genre).Id;

                DialogResult = true; // Закрываем окно успешно
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: проверьте правильность введенных данных. " + ex.Message);
            }
        }
    }
}