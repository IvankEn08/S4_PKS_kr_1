using LibraryApp.Data;
using LibraryApp.Models;
using System.Linq;
using System.Windows;

namespace LibraryApp
{
    public partial class AuthorWindow : Window
    {
        private readonly LibraryContext _context = new LibraryContext();

        public AuthorWindow()
        {
            InitializeComponent();
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            AuthorsGrid.ItemsSource = _context.Authors.ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new EditAuthorWindow(_context);

            if (window.ShowDialog() == true)
                LoadAuthors();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsGrid.SelectedItem is not Author author)
            {
                MessageBox.Show("Выберите автора.");
                return;
            }

            var window = new EditAuthorWindow(_context, author);

            if (window.ShowDialog() == true)
                LoadAuthors();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsGrid.SelectedItem is Author author)
            {
                var confirm = MessageBox.Show(
                    $"Удалить автора {author.LastName}?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirm == MessageBoxResult.Yes)
                {
                    _context.Authors.Remove(author);
                    _context.SaveChanges();
                    LoadAuthors();
                }
            }
        }
    }
}
