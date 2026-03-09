using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;

namespace LibraryApp
{
    public partial class BookWindow : Window
    {
        private readonly LibraryContext _context;
        private readonly Book _book;
        private readonly bool _isEdit;

        public BookWindow(LibraryContext context, Book book = null)
        {
            InitializeComponent();

            _context = context;

            AuthorsList.ItemsSource = _context.Authors.ToList();
            GenresList.ItemsSource = _context.Genres.ToList();

            if (book != null)
            {
                _isEdit = true;

                _book = _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.Genre)
                    .First(b => b.Id == book.Id);

                TitleBox.Text = _book.Title;
                YearBox.Text = _book.PublishYear.ToString();
                ISBNBox.Text = _book.ISBN;
                QuantityBox.Text = _book.QuantityInStock.ToString();

                if (_book.Author != null)
                    AuthorsList.SelectedItem = _book.Author;

                if (_book.Genre != null)
                    GenresList.SelectedItem = _book.Genre;
            }
            else
            {
                _isEdit = false;
                _book = new Book();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _book.Title = TitleBox.Text;
            _book.PublishYear = int.Parse(YearBox.Text);
            _book.ISBN = ISBNBox.Text;
            _book.QuantityInStock = int.Parse(QuantityBox.Text);

            _book.AuthorId = ((Author)AuthorsList.SelectedItem).Id;

            _book.GenreId = ((Genre)GenresList.SelectedItem).Id;

            if (!_isEdit)
                _context.Books.Add(_book);

            _context.SaveChanges();
            DialogResult = true;
        }
    }
}
