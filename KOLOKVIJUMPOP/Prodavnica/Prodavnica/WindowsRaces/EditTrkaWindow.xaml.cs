using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Prodavnica.Races.Service;
using Prodavnica.Races.Models;

namespace Prodavnica.Windows
{
    public partial class EditTrkaWindow : Window
    {
        private readonly RacingService _svc;

        public string Naziv => TxtNaziv.Text.Trim();
        public int StazaId => (int)(CbStaze.SelectedValue ?? 0);
        public IEnumerable<int> TrkaciIds => LbTrkaci.SelectedItems.Cast<Trkac>().Select(t => t.Id);

        public EditTrkaWindow(RacingService svc, string naziv = "", int stazaId = 0, List<int>? trkaciIds = null)
        {
            InitializeComponent();
            _svc = svc;

            // Dozvoli izbor SAMO neobrisanih
            var stazeActive = _svc.Staze.Where(s => !s.IsDeleted).ToList();
            var trkaciActive = _svc.Trkaci.Where(t => !t.IsDeleted).ToList();

            CbStaze.ItemsSource = stazeActive;
            CbStaze.DisplayMemberPath = "Naziv";
            CbStaze.SelectedValuePath = "Id";

            LbTrkaci.ItemsSource = trkaciActive;

            // Init vrednosti
            TxtNaziv.Text = naziv;

            // Preselektuj stazu samo ako je aktivna
            if (stazaId != 0 && stazeActive.Any(s => s.Id == stazaId))
                CbStaze.SelectedValue = stazaId;

            // Preselektuj samo aktivne trkače
            if (trkaciIds != null)
            {
                foreach (var t in trkaciActive.Where(x => trkaciIds.Contains(x.Id)))
                    LbTrkaci.SelectedItems.Add(t);
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Naziv) || StazaId == 0 || !TrkaciIds.Any())
            {
                MessageBox.Show("Unesite naziv, izaberite stazu i bar jednog trkača.");
                return;
            }
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
