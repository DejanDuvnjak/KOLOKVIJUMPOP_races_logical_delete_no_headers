
using System.Globalization;
using System.Windows;

namespace Prodavnica.Windows
{
    public partial class EditStazaWindow : Window
    {
        public string Naziv => TxtNaziv.Text.Trim();
        public double DuzinaKm { get; private set; }

        public EditStazaWindow(string naziv = "", double duzina = 0)
        {
            InitializeComponent();
            TxtNaziv.Text = naziv;
            TxtDuzina.Text = duzina == 0 ? "" : duzina.ToString(CultureInfo.InvariantCulture);
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Naziv))
            {
                MessageBox.Show("Naziv je obavezan.");
                return;
            }
            if (!double.TryParse(TxtDuzina.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var d) || d <= 0)
            {
                MessageBox.Show("Unesite ispravnu dužinu u kilometrima.");
                return;
            }
            DuzinaKm = d;
            DialogResult = true;
            Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}
