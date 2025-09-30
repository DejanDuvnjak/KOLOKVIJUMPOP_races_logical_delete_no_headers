using System.Linq;
using System.Windows;
using Prodavnica.Races.Service;
using Prodavnica.Races.Models;

namespace Prodavnica.Windows
{
    public partial class ManageTrkaciWindow : Window
    {
        private readonly RacingService _svc;

        public ManageTrkaciWindow(RacingService svc)
        {
            InitializeComponent();
            _svc = svc;
            BindGrid();
        }

        private void BindGrid()
        {
            DG.ItemsSource = _svc.Trkaci.Where(x => !x.IsDeleted).ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new EditTrkacWindow();
            if (dlg.ShowDialog() == true)
            {
                _svc.AddTrkac(dlg.Ime, dlg.Prezime, dlg.Email);
                BindGrid();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (DG.SelectedItem is Trkac t)
            {
                var dlg = new EditTrkacWindow(t.Ime, t.Prezime, t.Email);
                if (dlg.ShowDialog() == true)
                {
                    t.Ime = dlg.Ime;
                    t.Prezime = dlg.Prezime;
                    t.Email = dlg.Email;
                    _svc.SaveAll();
                    BindGrid();
                }
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (DG.SelectedItem is Trkac t)
            {
                if (MessageBox.Show($"Obrisati {t.Ime} {t.Prezime}?",
                                    "Potvrda", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _svc.DeleteTrkac(t.Id);
                    BindGrid();
                }
            }
        }
    }
}
