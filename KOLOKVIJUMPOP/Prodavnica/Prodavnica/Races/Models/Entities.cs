
using System.ComponentModel;

namespace Prodavnica.Races.Models
{
    public class Trkac
    {
        public int Id { get; set; }
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public string Email { get; set; } = "";
        [Browsable(false)]
        public bool IsDeleted { get; set; }
        public override string ToString() => $"{Ime} {Prezime}";
    }

    public class Staza
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = "";
        public double DuzinaKm { get; set; }
        [Browsable(false)]
        public bool IsDeleted { get; set; }

        public override string ToString() => $"{Naziv} ({DuzinaKm} km)";
    }

    public class Trka
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = "";
        public int StazaId { get; set; }
        [Browsable(false)]
        public bool IsDeleted { get; set; }
        public List<int> TrkaciIds { get; set; } = new();
    }
}
