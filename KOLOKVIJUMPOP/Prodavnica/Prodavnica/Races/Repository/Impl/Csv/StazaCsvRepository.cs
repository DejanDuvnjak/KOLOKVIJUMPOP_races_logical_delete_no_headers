
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Prodavnica.Races.Models;

namespace Prodavnica.Races.Repository.Impl.Csv
{
    public class StazaCsvRepository : BaseRaceCsvRepository
    {
        public List<Staza> Load()
        {
            EnsureFileExists(STAZE_FILE);
            var lines = File.ReadAllLines(STAZE_FILE);
            var list = new List<Staza>();
            foreach (var ln in lines)
            {
                if (string.IsNullOrWhiteSpace(ln)) continue;
                var p = ln.Split(';');
                if (p.Length < 3) continue;
                list.Add(new Staza
            {
                Id = int.Parse(p[0]),
                Naziv = p[1],
                DuzinaKm = double.Parse(p[2]),
                IsDeleted = p.Length > 3 && bool.TryParse(p[3], out var del) ? del : false
            });
            }
            return list;
        }
        public void Save(List<Staza> items)
        {
            EnsureDataDirExists();
            var sb = new System.Text.StringBuilder();
            foreach (var x in items)
                sb.AppendLine($"{x.Id};{x.Naziv};{x.DuzinaKm};{x.IsDeleted}");
            File.WriteAllText(STAZE_FILE, sb.ToString());
        }
    }
}
