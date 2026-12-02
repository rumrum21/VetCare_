
using System.Collections.Generic;
using VetCare.Models;

namespace VetCare.ViewModels
{
    public class DashboardViewModel
    {
        public int ToplamHayvanSahibi { get; set; }

        public int ToplamHayvan { get; set; }

        public int BugunkuMuayeneSayisi { get; set; }

        public int YaklasanAsiSayisi { get; set; }

        public List<Muayene> SonMuayeneler { get; set; } = new List<Muayene>();

        public List<Asi> YaklasanAsilar { get; set; } = new List<Asi>();

        public List<Ilac> KritikStoktakiIlaclar { get; set; } = new List<Ilac>();
    }
}
