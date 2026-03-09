using LibraryApp.Data;
using LibraryApp.Models;
using System;
using System.Windows;

namespace LibraryApp
{
    public partial class EditAuthorWindow : Window
    {
        private readonly LibraryContext _context;
        private readonly Author _author;
        private readonly bool _isEdit;

        public EditAuthorWindow(LibraryContext context, Author author = null)
        {
            InitializeComponent();

            _context = context;

            if (author != null)
            {
                _isEdit = true;
                _author = author;

                FirstNameBox.Text = author.FirstName;
                LastNameBox.Text = author.LastName;
                BirthDatePicker.SelectedDate = author.BirthDate;
                CountryBox.Text = author.Country;
            }
            else
            {
                _isEdit = false;
                _author = new Author();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _author.FirstName = FirstNameBox.Text;
            _author.LastName = LastNameBox.Text;
            _author.BirthDate = DateTime.SpecifyKind(
                BirthDatePicker.SelectedDate ?? DateTime.UtcNow,
                DateTimeKind.Utc);
            _author.Country = CountryBox.Text;

            if (!_isEdit)
                _context.Authors.Add(_author);

            _context.SaveChanges();
            DialogResult = true;
        }
    }
}
