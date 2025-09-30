using System;
using System.Linq;
using System.Windows;
using Prodavnica.Races.Service;
using Prodavnica.Races.Models;

namespace Prodavnica.Windows
{
    public partial class MainWindow : Window
    {
        private readonly RacingService _svc = new RacingService();

        public MainWindow()
        {
            InitializeComponent();
            LoadAndBind();
        }

        private void LoadAndBind()
        {
            _svc.LoadAll();
            DGCombined.ItemsSource = _svc.GetCombinedRows();
        }

        private void Reload_Click(object sender, RoutedEventArgs e) => LoadAndBind();

        private void ManageTrkaci_Click(object sender, RoutedEventArgs e)
        {
            var w = new ManageTrkaciWindow(_svc);
            w.Owner = this;
            w.ShowDialog();
            LoadAndBind();
        }
        private void ManageStaze_Click(object sender, RoutedEventArgs e)
        {
            var w = new ManageStazeWindow(_svc);
            w.Owner = this;
            w.ShowDialog();
            LoadAndBind();
        }
        private void ManageTrke_Click(object sender, RoutedEventArgs e)
        {
            var w = new ManageTrkeWindow(_svc);
            w.Owner = this;
            w.ShowDialog();
            LoadAndBind();
        }
    }
}
