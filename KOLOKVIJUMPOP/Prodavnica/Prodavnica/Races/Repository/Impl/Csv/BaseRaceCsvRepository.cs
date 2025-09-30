
using System.IO;

namespace Prodavnica.Races.Repository.Impl.Csv
{
    public class BaseRaceCsvRepository
    {
        protected static string BASE_DIR = ".\\Data";
        protected static string TRKACI_FILE = BASE_DIR + "\\trkaci.csv";
        protected static string STAZE_FILE = BASE_DIR + "\\staze.csv";
        protected static string TRKE_FILE = BASE_DIR + "\\trke.csv";

        protected static void EnsureDataDirExists()
        {
            if (!Directory.Exists(BASE_DIR)) Directory.CreateDirectory(BASE_DIR);
        }
        protected static void EnsureFileExists(string path)
        {
            EnsureDataDirExists();
            if (!File.Exists(path)) File.WriteAllText(path, "");
        }
    }
}
