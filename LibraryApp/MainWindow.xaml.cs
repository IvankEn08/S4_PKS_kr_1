using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LibraryApp
{
    public partial class MainWindow : Window
    {
        private readonly LibraryContext _context = new LibraryContext();

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadBooks();
            LoadFilters();
        }

        private void LoadFilters()
        {
            AuthorFilter.ItemsSource = _context.Authors.ToList();
            GenreFilter.ItemsSource = _context.Genres.ToList();
        }

        private void LoadBooks()
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            if (AuthorFilter.SelectedItem is Author author)
                query = query.Where(b => b.Author.Id == author.Id);

            if (GenreFilter.SelectedItem is Genre genre)
                query = query.Where(b => b.Genre.Id == genre.Id);

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string text = SearchBox.Text;

                query = query.Where(b =>
                    EF.Functions.ILike(b.Title, $"%{text}%") ||
                    EF.Functions.ILike(b.Author.LastName, $"%{text}%") ||
                    EF.Functions.ILike(b.Genre.Name, $"%{text}%"));
            }

            BooksGrid.ItemsSource = query.ToList();
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadBooks();
        }

        private void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadBooks();
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            AuthorFilter.SelectedItem = null;
            GenreFilter.SelectedItem = null;
            LoadBooks();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Book book)
            {
                var confirm = MessageBox.Show(
                    $"Удалить книгу \"{book.Title}\"?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirm == MessageBoxResult.Yes)
                {
                    _context.Books.Remove(book);
                    _context.SaveChanges();
                    LoadBooks();
                }
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new BookWindow(_context);

            if (window.ShowDialog() == true)
                LoadBooks();
        }


        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is not Book selectedBook)
            {
                MessageBox.Show("Выберите книгу для редактирования.");
                return;
            }

            var window = new BookWindow(_context, selectedBook);

            if (window.ShowDialog() == true)
                LoadBooks();
        }


        private void Authors_Click(object sender, RoutedEventArgs e)
        {
            new AuthorWindow().ShowDialog();
            LoadFilters();
            LoadBooks();
        }

        private void Genres_Click(object sender, RoutedEventArgs e)
        {
            new GenreWindow().ShowDialog();
            LoadFilters();
            LoadBooks();
        }
    }
}
