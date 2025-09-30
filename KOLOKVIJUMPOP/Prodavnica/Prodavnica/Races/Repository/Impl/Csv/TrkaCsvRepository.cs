
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Prodavnica.Races.Models;

namespace Prodavnica.Races.Repository.Impl.Csv
{
    public class TrkaCsvRepository : BaseRaceCsvRepository
    {
        public List<Trka> Load()
        {
            EnsureFileExists(TRKE_FILE);
            var lines = File.ReadAllLines(TRKE_FILE);
            var list = new List<Trka>();
            foreach (var ln in lines)
            {
                if (string.IsNullOrWhiteSpace(ln)) continue;
                var p = ln.Split(';');
                if (p.Length < 4) continue;
                var ids = string.IsNullOrWhiteSpace(p[3]) ? new List<int>() :
                          p[3].Split(',').Where(x=>!string.IsNullOrWhiteSpace(x)).Select(int.Parse).ToList();
                list.Add(new Trka
            {
                Id = int.Parse(p[0]),
                Naziv = p[1],
                StazaId = int.Parse(p[2]),
                TrkaciIds = string.IsNullOrWhiteSpace(p[3]) ? new List<int>() : p[3].Split(',').Where(x=>!string.IsNullOrWhiteSpace(x)).Select(int.Parse).ToList(),
                IsDeleted = p.Length > 4 && bool.TryParse(p[4], out var del) ? del : false
            });
            }
            return list;
        }
        public void Save(List<Trka> items)
        {
            EnsureDataDirExists();
            var sb = new System.Text.StringBuilder();
            foreach (var x in items)
                sb.AppendLine($"{x.Id};{x.Naziv};{x.StazaId};{string.Join(",", x.TrkaciIds)};{x.IsDeleted}");
            File.WriteAllText(TRKE_FILE, sb.ToString());
        }
    }
}
