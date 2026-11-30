using ProjectApp.ServiceAbstractions;
using ProjektApp.DataModel;

namespace ProjektApp.ConsoleApp.UI;

public sealed class EmployeeMenu
{
    private readonly ISklepService _sklep;

    public EmployeeMenu(ISklepService sklep) => _sklep = sklep;

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== PRACOWNIK — ZARZĄDZANIE MAGAZYNEM ===");
            Console.WriteLine("1) Pokaż stany magazynowe");
            Console.WriteLine("2) Zmień stan magazynowy");
            Console.WriteLine("3) Usuń towar");
            Console.WriteLine("0) Powrót");
            Console.Write("Wybierz opcję: ");

            switch (Console.ReadLine())
            {
                case "1": ShowCatalog(_sklep); MenuHelpers.Pause(); break;
                case "2": UpdateStock(); MenuHelpers.Pause(); break;
                case "3": DeleteProduct(); MenuHelpers.Pause(); break;
                case "0": return;
                default: MenuHelpers.InvalidChoice(); break;
            }
        }
    }

    private void UpdateStock()
    {
        var produkty = GetProducts(_sklep);
        if (produkty.Count == 0) { Console.WriteLine("Brak towarów."); return; }
        ShowProducts(produkty);

        var id = MenuHelpers.ReadInt("ID towaru: ");
        var stan = MenuHelpers.ReadInt("Nowa liczba sztuk: ");
        if (!id.HasValue || !stan.HasValue || stan.Value < 0)
        {
            Console.WriteLine("Podaj poprawne ID i nieujemną liczbę sztuk.");
            return;
        }

        Console.WriteLine(_sklep.ZaktualizujStanMagazynowy(id.Value, stan.Value)
            ? "Zaktualizowano stan magazynowy."
            : "Nie znaleziono towaru.");
    }

    private void DeleteProduct()
    {
        var produkty = GetProducts(_sklep);
        if (produkty.Count == 0) { Console.WriteLine("Brak towarów."); return; }
        ShowProducts(produkty);

        var id = MenuHelpers.ReadInt("ID towaru do usunięcia: ");
        if (!id.HasValue) return;
        Console.Write("Czy na pewno usunąć? (t/n): ");
        if (!string.Equals(Console.ReadLine(), "t", StringComparison.OrdinalIgnoreCase)) return;

        Console.WriteLine(_sklep.UsunTowar(id.Value)
            ? "Usunięto towar."
            : "Nie znaleziono towaru.");
    }

    public static void ShowCatalog(ISklepService sklep)
    {
        var produkty = GetProducts(sklep);
        if (produkty.Count == 0) Console.WriteLine("Oferta jest pusta.");
        else ShowProducts(produkty);
    }

    public static List<Towar> GetProducts(ISklepService sklep) => sklep.GetGryPlanszowe()
        .Cast<Towar>()
        .Concat(sklep.GetPodreczniki())
        .OrderBy(p => p.Nazwa)
        .ToList();

    private static void ShowProducts(IEnumerable<Towar> produkty)
    {
        foreach (var p in produkty)
        {
            var typ = p is GraPlanszowa ? "Gra planszowa" : "Podręcznik";
            Console.WriteLine($"{p.Id}) {p.Nazwa} | {typ} | {p.Cena:C} | magazyn: {p.StanMagazynowy}");
        }
    }
}
