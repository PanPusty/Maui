using System.Collections.ObjectModel;

using System.Collections.ObjectModel;

namespace Kinoklatka;

public class Rezerwacja
{
    public string ImieNazwisko { get; set; } = string.Empty;
    public string Film { get; set; } = string.Empty;
    public int LiczbaBiletow { get; set; }
    public bool CzyZnizkaUczniowska { get; set; }
    public string InformacjaOZnizce => CzyZnizkaUczniowska ? "Tak (-20%)" : "Nie (cena regularna)";
    public ObservableCollection<Dodatek> WybranePrzekaski { get; set; } = new();
    public double KwotaKoncowa { get; set; }
    public bool CzyMaPrzekaski => WybranePrzekaski != null && WybranePrzekaski.Count > 0;
}
