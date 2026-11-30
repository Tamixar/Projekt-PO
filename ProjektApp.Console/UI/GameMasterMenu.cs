using ProjectApp.ServiceAbstractions;
using ProjektApp.DataModel;

namespace ProjektApp.ConsoleApp.UI;

public sealed class GameMasterMenu
{
    private readonly ISesjaRpgService _sesje;
    private readonly IMGService _mistrzowieGry;

    public GameMasterMenu(ISesjaRpgService sesje, IMGService mistrzowieGry)
    {
        _sesje = sesje;
        _mistrzowieGry = mistrzowieGry;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== MISTRZ GRY — SESJE RPG ===");
            Console.WriteLine("1) Pokaż mistrzów gry");
            Console.WriteLine("2) Pokaż sesje");
            Console.WriteLine("3) Utwórz sesję");
            Console.WriteLine("4) Zmień status sesji");
            Console.WriteLine("5) Usuń sesję");
            Console.WriteLine("0) Powrót");
            Console.Write("Wybierz opcję: ");

            switch (Console.ReadLine())
            {
                case "1": ShowGameMasters(); MenuHelpers.Pause(); break;
                case "2": ShowSessions(_sesje.GetAll()); MenuHelpers.Pause(); break;
                case "3": CreateSession(); MenuHelpers.Pause(); break;
                case "4": ChangeStatus(); MenuHelpers.Pause(); break;
                case "5": DeleteSession(); MenuHelpers.Pause(); break;
                case "0": return;
                default: MenuHelpers.InvalidChoice(); break;
            }
        }
    }

    private void ShowGameMasters()
    {
        var mistrzowie = _mistrzowieGry.GetAll();
        if (mistrzowie.Count == 0) { Console.WriteLine("Brak mistrzów gry."); return; }
        foreach (var mg in mistrzowie)
            Console.WriteLine($"{mg.Id}) {mg.Imie} {mg.Nazwisko} — {mg.Email}");
    }

    private void CreateSession()
    {
        ShowGameMasters();
        var mgId = MenuHelpers.ReadInt("ID mistrza gry: ");
        if (!mgId.HasValue || !_mistrzowieGry.GetAll().Any(mg => mg.Id == mgId.Value))
        {
            Console.WriteLine("Nie znaleziono mistrza gry.");
            return;
        }

        var system = MenuHelpers.ReadText("System RPG: ");
        var dateText = MenuHelpers.ReadText("Data i godzina (rrrr-MM-dd HH:mm): ");
        if (!DateTime.TryParse(dateText, out var date))
        {
            Console.WriteLine("Nieprawidłowa data.");
            return;
        }

        var maxGraczy = MenuHelpers.ReadInt("Maksymalna liczba graczy: ");
        if (!maxGraczy.HasValue || maxGraczy.Value <= 0)
        {
            Console.WriteLine("Liczba miejsc musi być większa od zera.");
            return;
        }

        try
        {
            var id = _sesje.UtworzSesje(system, date, mgId.Value, maxGraczy.Value);
            Console.WriteLine($"Utworzono sesję nr {id}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Nie udało się utworzyć sesji: {ex.Message}");
        }
    }

    private void ChangeStatus()
    {
        var sesje = _sesje.GetAll();
        if (sesje.Count == 0) { Console.WriteLine("Brak sesji."); return; }
        ShowSessions(sesje);
        var id = MenuHelpers.ReadInt("ID sesji: ");
        if (!id.HasValue) return;
        var status = MenuHelpers.ReadText("Nowy status: ");
        Console.WriteLine(_sesje.ZmienStatus(id.Value, status)
            ? "Zmieniono status."
            : "Nie znaleziono sesji.");
    }

    private void DeleteSession()
    {
        var sesje = _sesje.GetAll();
        if (sesje.Count == 0) { Console.WriteLine("Brak sesji."); return; }
        ShowSessions(sesje);
        var id = MenuHelpers.ReadInt("ID sesji do usunięcia: ");
        if (!id.HasValue) return;
        Console.WriteLine(_sesje.Delete(id.Value)
            ? "Usunięto sesję."
            : "Nie znaleziono sesji.");
    }

    public static void ShowSessions(IEnumerable<Sesja> sesje)
    {
        var lista = sesje.ToList();
        if (lista.Count == 0) { Console.WriteLine("Brak sesji RPG."); return; }

        foreach (var s in lista)
        {
            var data = s.DataOdbycia?.ToString("g") ?? "brak daty";
            var mg = s.Prowadzacy is null ? "brak" : $"{s.Prowadzacy.Imie} {s.Prowadzacy.Nazwisko}";
            var limit = s.LiczbaGraczy?.ToString() ?? "bez limitu";
            Console.WriteLine($"{s.Id}) {s.System} | {data} | MG: {mg} | gracze: {s.Gracze.Count}/{limit} | {s.Status}");
        }
    }
}
