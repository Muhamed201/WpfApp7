using System.Windows;
using WpfApp7.Models;

namespace WpfApp7
{
    public partial class GenreWindow : Window
    {
        public Genre Genre { get; set; }

        public GenreWindow(Genre genre)
        {
            InitializeComponent();
            Genre = genre;
            TxtName.Text = Genre.Name;
            TxtDescription.Text = Genre.Description;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Genre.Name = TxtName.Text;
            Genre.Description = TxtDescription.Text;
            DialogResult = true;
        }
    }
}