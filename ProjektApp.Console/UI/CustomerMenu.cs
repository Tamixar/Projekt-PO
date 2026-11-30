using ProjectApp.ServiceAbstractions;
using ProjektApp.DataModel;

namespace ProjektApp.ConsoleApp.UI;

public sealed class CustomerMenu
{
    private readonly IKlientService _klienci;
    internal ISklepService Sklep { get; }
    private readonly ISesjaRpgService _sesje;

    public CustomerMenu(IKlientService klienci, ISklepService sklep, ISesjaRpgService sesje)
    {
        _klienci = klienci;
        Sklep = sklep;
        _sesje = sesje;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== KLIENT ===");
            Console.WriteLine("1) Zarejestruj konto");
            Console.WriteLine("2) Wybierz klienta i otwórz profil");
            Console.WriteLine("0) Powrót");
            Console.Write("Wybierz opcję: ");

            switch (Console.ReadLine())
            {
                case "1": RegisterCustomer(); MenuHelpers.Pause(); break;
                case "2": SelectCustomer(); break;
                case "0": return;
                default: MenuHelpers.InvalidChoice(); break;
            }
        }
    }

    private void RegisterCustomer()
    {
        Console.WriteLine("=== REJESTRACJA KLIENTA ===");
        var imie = MenuHelpers.ReadText("Imię: ");
        var nazwisko = MenuHelpers.ReadText("Nazwisko: ");
        var email = MenuHelpers.ReadText("E-mail: ");
        var haslo = MenuHelpers.ReadText("Hasło: ");

        try
        {
            var id = _klienci.UtworzKlienta(imie, nazwisko, email, haslo);
            Console.WriteLine($"Konto utworzone. ID klienta: {id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Nie udało się utworzyć konta: {ex.Message}");
        }
    }

    private void SelectCustomer()
    {
        var klienci = _klienci.GetAll();
        if (klienci.Count == 0)
        {
            Console.WriteLine("Brak klientów.");
            MenuHelpers.Pause();
            return;
        }

        foreach (var k in klienci)
            Console.WriteLine($"{k.Id}) {k.Imie} {k.Nazwisko} — {k.Email}");

        var id = MenuHelpers.ReadInt("Podaj ID klienta: ");
        var klient = id.HasValue ? _klienci.Get(id.Value) : null;
        if (klient is null)
        {
            Console.WriteLine("Nie znaleziono klienta.");
            MenuHelpers.Pause();
            return;
        }

        CustomerDetailsMenu(klient);
    }

    private void CustomerDetailsMenu(Klient klient)
    {
        var koszyk = new Dictionary<int, int>();

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== KLIENT: {klient.Imie} {klient.Nazwisko} ===");
            Console.WriteLine("1) Dodaj towar do koszyka");
            Console.WriteLine("2) Pokaż i zmień koszyk");
            Console.WriteLine("3) Złóż zamówienie");
            Console.WriteLine("4) Historia zamówień");
            Console.WriteLine("5) Zapisz się na sesję RPG");
            Console.WriteLine("6) Wypisz się z sesji RPG");
            Console.WriteLine("0) Powrót");
            Console.Write("Wybierz opcję: ");

            switch (Console.ReadLine())
            {
                case "1": EmployeeMenu.ShowCatalog(Sklep); AddToCart(koszyk); MenuHelpers.Pause(); break;
                case "2": ShowCart(koszyk); MenuHelpers.Pause(); break;
                case "3": PlaceOrder(klient.Id!.Value, koszyk); MenuHelpers.Pause(); break;
                case "4": ShowOrders(klient.Id!.Value); MenuHelpers.Pause(); break;
                case "5": RegisterForSession(klient.Id!.Value); MenuHelpers.Pause(); break;
                case "6": UnregisterFromSession(klient.Id!.Value); MenuHelpers.Pause(); break;
                case "0": return;
                default: MenuHelpers.InvalidChoice(); break;
            }
        }
    }

    private void AddToCart(Dictionary<int, int> koszyk)
    {
        var id = MenuHelpers.ReadInt("ID towaru (0 — anuluj): ");
        if (!id.HasValue || id.Value == 0) return;
        var ilosc = MenuHelpers.ReadInt("Liczba sztuk: ");
        if (!ilosc.HasValue || ilosc.Value <= 0)
        {
            Console.WriteLine("Liczba sztuk musi być większa od zera.");
            return;
        }

        koszyk[id.Value] = koszyk.GetValueOrDefault(id.Value) + ilosc.Value;
        Console.WriteLine("Dodano towar do koszyka.");
    }

    private void ShowCart(Dictionary<int, int> koszyk)
    {
        if (koszyk.Count == 0)
        {
            Console.WriteLine("Koszyk jest pusty.");
            return;
        }

        var towary = EmployeeMenu.GetProducts(Sklep).ToDictionary(t => t.Id);
        decimal suma = 0;
        foreach (var pozycja in koszyk)
        {
            if (towary.TryGetValue(pozycja.Key, out var towar))
            {
                var wartosc = (towar.Cena ?? 0m) * pozycja.Value;
                suma += wartosc;
                Console.WriteLine($"{towar.Nazwa} × {pozycja.Value} — {wartosc:C}");
            }
        }
        Console.WriteLine($"Razem: {suma:C}");

        var id = MenuHelpers.ReadInt("ID towaru do usunięcia (pusty Enter — bez zmian): ", true);
        if (id.HasValue)
            Console.WriteLine(koszyk.Remove(id.Value) ? "Usunięto z koszyka." : "Nie ma takiego towaru w koszyku.");
    }

    private void PlaceOrder(int klientId, Dictionary<int, int> koszyk)
    {
        if (koszyk.Count == 0)
        {
            Console.WriteLine("Koszyk jest pusty.");
            return;
        }

        try
        {
            var id = Sklep.UtworzZamowienie(klientId, new Dictionary<int, int>(koszyk));
            koszyk.Clear();
            Console.WriteLine($"Złożono zamówienie nr {id}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Nie udało się złożyć zamówienia: {ex.Message}");
        }
    }

    private void ShowOrders(int klientId)
    {
        var zamowienia = Sklep.GetZamowieniaKlienta(klientId);
        if (zamowienia.Count == 0)
        {
            Console.WriteLine("Brak zamówień.");
            return;
        }

        foreach (var z in zamowienia.OrderByDescending(x => x.DataZamowienia))
            Console.WriteLine($"#{z.Id} | {z.DataZamowienia:g} | {z.WartoscCalkowita:C} | pozycji: {z.Pozycje.Count}");
    }

    private void RegisterForSession(int klientId)
    {
        var sesje = _sesje.GetAll();
        if (sesje.Count == 0) { Console.WriteLine("Brak sesji RPG."); return; }
        GameMasterMenu.ShowSessions(sesje);
        var id = MenuHelpers.ReadInt("ID sesji: ");
        if (!id.HasValue) return;
        Console.WriteLine(_sesje.ZapiszGracza(id.Value, klientId)
            ? "Zapisano na sesję."
            : "Nie udało się zapisać — sesja może być pełna.");
    }

    private void UnregisterFromSession(int klientId)
    {
        var sesje = _sesje.GetAll().Where(s => s.Gracze.Any(g => g.Id == klientId)).ToList();
        if (sesje.Count == 0) { Console.WriteLine("Klient nie jest zapisany na żadną sesję."); return; }
        GameMasterMenu.ShowSessions(sesje);
        var id = MenuHelpers.ReadInt("ID sesji: ");
        if (!id.HasValue) return;
        Console.WriteLine(_sesje.UsunGracza(id.Value, klientId)
            ? "Wypisano z sesji."
            : "Nie udało się wypisać z sesji.");
    }
}
