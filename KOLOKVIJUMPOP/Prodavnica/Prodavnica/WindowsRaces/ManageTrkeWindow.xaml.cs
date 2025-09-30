
using System.Linq;
using System.Windows;
using Prodavnica.Races.Service;
using Prodavnica.Races.Models;
using System.Windows.Controls;

namespace Prodavnica.Windows
{
    public partial class ManageTrkeWindow : Window
    {
        private readonly RacingService _svc;
        public ManageTrkeWindow(RacingService svc)
        {
            InitializeComponent();
            _svc = svc;
            Refresh();
        }
        private void Refresh()
        {
            // Projektuj u čitljiv prikaz
            var rows =
                from trka in _svc.Trke.Where(t=>!t.IsDeleted)
                let staza = _svc.Staze.FirstOrDefault(s => s.Id == trka.StazaId)
                select new { trka.Id, trka.Naziv, Staza = staza?.Naziv, Trkaci = string.Join(", ", trka.TrkaciIds.Select(id => _svc.Trkaci.FirstOrDefault(t => t.Id == id)?.ToString())) };
            DG.ItemsSource = rows.ToList();
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new EditTrkaWindow(_svc);
            if (dlg.ShowDialog() == true)
            {
                _svc.AddTrka(dlg.Naziv, dlg.StazaId, dlg.TrkaciIds);
                Refresh();
            }
        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (DG.SelectedItem == null) return;
            dynamic row = DG.SelectedItem;
            int id = row.Id;
            var trka = _svc.Trke.First(x => x.Id == id);
            var dlg = new EditTrkaWindow(_svc, trka.Naziv, trka.StazaId, trka.TrkaciIds.ToList());
            if (dlg.ShowDialog() == true)
            {
                trka.Naziv = dlg.Naziv; trka.StazaId = dlg.StazaId; trka.TrkaciIds = dlg.TrkaciIds.ToList();
                _svc.SaveAll();
                Refresh();
            }
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (DG.SelectedItem == null) return;
            dynamic row = DG.SelectedItem;
            int id = row.Id;
            if (MessageBox.Show("Obrisati trku?", "Potvrda", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _svc.DeleteTrka(id);
                Refresh();
            }
        }
        private void DG_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == nameof(Trka.IsDeleted))
            {
                e.Cancel = true; // ne pravi kolonu
            }
        }
    }
}
