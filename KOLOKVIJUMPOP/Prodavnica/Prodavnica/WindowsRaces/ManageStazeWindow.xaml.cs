using System.Linq;
using System.Windows;
using Prodavnica.Races.Service;
using Prodavnica.Races.Models;

namespace Prodavnica.Windows
{
    public partial class ManageStazeWindow : Window
    {
        private readonly RacingService _svc;

        public ManageStazeWindow(RacingService svc)
        {
            InitializeComponent();
            _svc = svc;
            BindGrid();
        }

        private void BindGrid()
        {
            DG.ItemsSource = _svc.Staze.Where(x => !x.IsDeleted).ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new EditStazaWindow();
            if (dlg.ShowDialog() == true)
            {
                _svc.AddStaza(dlg.Naziv, dlg.DuzinaKm);
                BindGrid();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (DG.SelectedItem is Staza s)
            {
                var dlg = new EditStazaWindow(s.Naziv, s.DuzinaKm);
                if (dlg.ShowDialog() == true)
                {
                    s.Naziv = dlg.Naziv;
                    s.DuzinaKm = dlg.DuzinaKm;
                    _svc.SaveAll();
                    BindGrid();
                }
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (DG.SelectedItem is Staza s)
            {
                if (!_svc.DeleteStaza(s.Id))
                {
                    MessageBox.Show("Staza je korišćena u nekoj trci. Uklonite referencu pre brisanja.");
                    return;
                }
                BindGrid();
            }
        }
    }
}
