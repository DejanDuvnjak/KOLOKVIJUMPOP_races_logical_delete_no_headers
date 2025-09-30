
using System.Windows;

namespace Prodavnica.Windows
{
    public partial class EditTrkacWindow : Window
    {
        public string Ime => TxtIme.Text.Trim();
        public string Prezime => TxtPrezime.Text.Trim();
        public string Email => TxtEmail.Text.Trim();

        public EditTrkacWindow(string ime = "", string prezime = "", string email = "")
        {
            InitializeComponent();
            TxtIme.Text = ime;
            TxtPrezime.Text = prezime;
            TxtEmail.Text = email;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Ime) || string.IsNullOrWhiteSpace(Prezime))
            {
                MessageBox.Show("Ime i prezime su obavezni.");
                return;
            }
            DialogResult = true;
            Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}
