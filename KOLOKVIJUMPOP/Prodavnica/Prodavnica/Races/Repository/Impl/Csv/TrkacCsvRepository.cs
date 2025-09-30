
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Prodavnica.Races.Models;

namespace Prodavnica.Races.Repository.Impl.Csv
{
    public class TrkacCsvRepository : BaseRaceCsvRepository
    {
        public List<Trkac> Load()
        {
            EnsureFileExists(TRKACI_FILE);
            var lines = File.ReadAllLines(TRKACI_FILE);
            var list = new List<Trkac>();
            foreach (var ln in lines)
            {
                if (string.IsNullOrWhiteSpace(ln)) continue;
                var p = ln.Split(';');
                if (p.Length < 4) continue;
                list.Add(new Trkac
            {
                Id = int.Parse(p[0]),
                Ime = p[1],
                Prezime = p[2],
                Email = p[3],
                IsDeleted = p.Length > 4 && bool.TryParse(p[4], out var del) ? del : false
            });
            }
            return list;
        }
        public void Save(List<Trkac> items)
        {
            EnsureDataDirExists();
            var sb = new System.Text.StringBuilder();
            foreach (var x in items)
                sb.AppendLine($"{x.Id};{x.Ime};{x.Prezime};{x.Email};{x.IsDeleted}");
            File.WriteAllText(TRKACI_FILE, sb.ToString());
        }
    }
}
