
using System;
using System.Collections.Generic;
using System.Linq;
using Prodavnica.Races.Models;
using Prodavnica.Races.Repository.Impl.Csv;

namespace Prodavnica.Races.Service
{
    public class RacingService
    {
        public List<Trkac> Trkaci { get; private set; } = new();
        public List<Staza> Staze { get; private set; } = new();
        public List<Trka> Trke { get; private set; } = new();

        private readonly TrkacCsvRepository _trkaciRepo = new();
        private readonly StazaCsvRepository _stazeRepo = new();
        private readonly TrkaCsvRepository _trkeRepo = new();

        public void LoadAll()
        {
            Trkaci = _trkaciRepo.Load();
            Staze = _stazeRepo.Load();
            Trke = _trkeRepo.Load();
        }
        public void SaveAll()
        {
            _trkaciRepo.Save(Trkaci);
            _stazeRepo.Save(Staze);
            _trkeRepo.Save(Trke);
        }

        public IEnumerable<object> GetCombinedRows()
        {
            var q =
                from trka in Trke.Where(t=>!t.IsDeleted)
                join staza in Staze.Where(s=>!s.IsDeleted) on trka.StazaId equals staza.Id
                from trkacId in trka.TrkaciIds
                join trkac in Trkaci.Where(t=>!t.IsDeleted) on trkacId equals trkac.Id
                select new
                {
                    ImeTrkaca = $"{trkac.Ime} {trkac.Prezime}",
                    ImeTrke = trka.Naziv,
                    ImeStaze = staza.Naziv
                };
            return q.ToList();
        }

        private static int NextId<T>(IEnumerable<T> items)
        {
            var prop = typeof(T).GetProperty("Id");
            if (prop == null) return 1;
            var max = items.Select(x => (int)(prop.GetValue(x) ?? 0)).DefaultIfEmpty(0).Max();
            return max + 1;
        }

        // CRUD helperi:
        public Trkac AddTrkac(string ime, string prezime, string email)
        {
            var t = new Trkac { Id = NextId(Trkaci), Ime = ime, Prezime = prezime, Email = email };
            Trkaci.Add(t); _trkaciRepo.Save(Trkaci); return t;
        }
        public Staza AddStaza(string naziv, double duzinaKm)
        {
            var s = new Staza { Id = NextId(Staze), Naziv = naziv, DuzinaKm = duzinaKm };
            Staze.Add(s); _stazeRepo.Save(Staze); return s;
        }
        public Trka AddTrka(string naziv, int stazaId, IEnumerable<int> trkaciIds)
        {
            var tr = new Trka { Id = NextId(Trke), Naziv = naziv, StazaId = stazaId, TrkaciIds = trkaciIds.ToList() };
            Trke.Add(tr); _trkeRepo.Save(Trke); return tr;
        }
        public bool DeleteStaza(int id)
        {
            // ako aktivna trka koristi stazu, zabrani
            if (Trke.Any(t => !t.IsDeleted && t.StazaId == id)) return false;
            var s = Staze.FirstOrDefault(x => x.Id == id);
            if (s != null) { s.IsDeleted = true; _stazeRepo.Save(Staze); }
            return true;
        }
        public void DeleteTrkac(int id)
        {
            // logičko brisanje + ukloni iz svih trka
            foreach (var tr in Trke.Where(t=>!t.IsDeleted)) tr.TrkaciIds.RemoveAll(x => x == id);
            var t = Trkaci.FirstOrDefault(x => x.Id == id);
            if (t != null) t.IsDeleted = true;
            _trkeRepo.Save(Trke); _trkaciRepo.Save(Trkaci);
        }
        public void DeleteTrka(int id)
        {
            var tr = Trke.FirstOrDefault(x => x.Id == id);
            if (tr != null) { tr.IsDeleted = true; _trkeRepo.Save(Trke); }
        }
    }
}
