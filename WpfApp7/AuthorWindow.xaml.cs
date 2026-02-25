using System.Windows;
using WpfApp7.Models;

namespace WpfApp7
{
    public partial class AuthorWindow : Window
    {
        public Author Author { get; set; }

        public AuthorWindow(Author author)
        {
            InitializeComponent();
            Author = author;
            TxtFirstName.Text = Author.FirstName;
            TxtLastName.Text = Author.LastName;
            TxtCountry.Text = Author.Country;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Author.FirstName = TxtFirstName.Text;
            Author.LastName = TxtLastName.Text;
            Author.Country = TxtCountry.Text;
            DialogResult = true;
        }
    }
}