using LibraryApp.Data;
using LibraryApp.Models;
using System.Windows;

namespace LibraryApp
{
    public partial class EditGenreWindow : Window
    {
        private readonly LibraryContext _context;
        private readonly Genre _genre;
        private readonly bool _isEdit;

        public EditGenreWindow(LibraryContext context, Genre genre = null)
        {
            InitializeComponent();

            _context = context;

            if (genre != null)
            {
                _isEdit = true;
                _genre = genre;

                NameBox.Text = genre.Name;
                DescriptionBox.Text = genre.Description;
            }
            else
            {
                _isEdit = false;
                _genre = new Genre();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _genre.Name = NameBox.Text;
            _genre.Description = DescriptionBox.Text;

            if (!_isEdit)
                _context.Genres.Add(_genre);

            _context.SaveChanges();
            DialogResult = true;
        }
    }
}
