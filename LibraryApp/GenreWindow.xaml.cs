using LibraryApp.Data;
using LibraryApp.Models;
using System.Linq;
using System.Windows;

namespace LibraryApp
{
    public partial class GenreWindow : Window
    {
        private readonly LibraryContext _context = new LibraryContext();

        public GenreWindow()
        {
            InitializeComponent();
            LoadGenres();
        }

        private void LoadGenres()
        {
            GenresGrid.ItemsSource = _context.Genres.ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new EditGenreWindow(_context);

            if (window.ShowDialog() == true)
                LoadGenres();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (GenresGrid.SelectedItem is not Genre genre)
            {
                MessageBox.Show("Выберите жанр.");
                return;
            }

            var window = new EditGenreWindow(_context, genre);

            if (window.ShowDialog() == true)
                LoadGenres();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (GenresGrid.SelectedItem is Genre genre)
            {
                var confirm = MessageBox.Show(
                    $"Удалить жанр \"{genre.Name}\"?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirm == MessageBoxResult.Yes)
                {
                    _context.Genres.Remove(genre);
                    _context.SaveChanges();
                    LoadGenres();
                }
            }
        }
    }
}
