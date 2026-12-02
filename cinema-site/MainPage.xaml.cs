using Kinoklatka;
using System.Collections.ObjectModel;
using System.Linq;

namespace Kinoklatka;

public partial class MainPage : ContentPage
{
    private const double CenaBiletuBazowa = 25.0;
    public ObservableCollection<Dodatek> Koszyk { get; set; } = new();

    public MainPage()
    {
        InitializeComponent();
        KoszykCollectionView.ItemsSource = Koszyk;
        PrzeliczCene();
    }

    private void DodajPrzekaske(string nazwa, double cena)
    {
        Koszyk.Add(new Dodatek { Nazwa = nazwa, Cena = cena });
        PrzeliczCene();
    }

    private void OnDodajPopcornClicked(object sender, EventArgs e) => DodajPrzekaske("Popcorn duży", 18.00);
    private void OnDodajNachosyClicked(object sender, EventArgs e) => DodajPrzekaske("Nachosy z sosem", 22.00);
    private void OnDodajNapojClicked(object sender, EventArgs e) => DodajPrzekaske("Napój 0,5l", 12.00);

    private void OnUsunPrzekaskeClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is Dodatek wybranyDodatek)
        {
            Koszyk.Remove(wybranyDodatek);
            PrzeliczCene();
        }
    }

    private void OnParametryChanged(object sender, EventArgs e)
    {
        PrzeliczCene();
    }

    private double ObliczKwoteCalkowita()
    {
        int liczbaBiletow = (int)BiletyStepper.Value;
        double kosztBiletow = liczbaBiletow * CenaBiletuBazowa;

        if (ZnizkaSwitch.IsToggled)
        {
            kosztBiletow *= 0.80;
        }

        double kosztPrzekasek = Koszyk.Sum(p => p.Cena);
        return kosztBiletow + kosztPrzekasek;
    }

    private void PrzeliczCene()
    {
        if (AktualnaCenaLabel == null) return;
        double suma = ObliczKwoteCalkowita();
        AktualnaCenaLabel.Text = $"Aktualna kwota do zapłaty: {suma:F2} zł";
    }

    private async void OnKupBiletClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ImieEntry.Text))
        {
            BladLabel.Text = "Błąd: Podaj imię i nazwisko widza!";
            BladLabel.IsVisible = true;
            await DisplayAlert("Brak danych", "Wpisz imię i nazwisko widza przed przejściem dalej.", "OK");
            return;
        }

        if (FilmPicker.SelectedItem == null)
        {
            BladLabel.Text = "Błąd: Wybierz film z listy!";
            BladLabel.IsVisible = true;
            await DisplayAlert("Brak wyboru", "Wybierz film z repertuaru.", "OK");
            return;
        }

        BladLabel.IsVisible = false;

        var zamowienie = new Rezerwacja
        {
            ImieNazwisko = ImieEntry.Text.Trim(),
            Film = FilmPicker.SelectedItem.ToString() ?? string.Empty,
            LiczbaBiletow = (int)BiletyStepper.Value,
            CzyZnizkaUczniowska = ZnizkaSwitch.IsToggled,
            WybranePrzekaski = new ObservableCollection<Dodatek>(Koszyk),
            KwotaKoncowa = ObliczKwoteCalkowita()
        };

        await Navigation.PushAsync(new BiletPage(zamowienie));
    }
}
