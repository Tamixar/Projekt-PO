using ProjectApp.ServiceAbstractions;

namespace ProjektApp.ConsoleApp.UI;

public sealed class MainMenu
{
    private readonly CustomerMenu _customerMenu;
    private readonly EmployeeMenu _employeeMenu;
    private readonly GameMasterMenu _gameMasterMenu;

    public MainMenu(IKlientService klienci, ISklepService sklep,
        ISesjaRpgService sesje, IMGService mistrzowieGry)
    {
        _customerMenu = new CustomerMenu(klienci, sklep, sesje);
        _employeeMenu = new EmployeeMenu(sklep);
        _gameMasterMenu = new GameMasterMenu(sesje, mistrzowieGry);
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=======================================");
            Console.WriteLine("  SKLEP Z GRAMI PLANSZOWYMI I RPG");
            Console.WriteLine("=======================================");
            Console.WriteLine("1) Klient");
            Console.WriteLine("2) Pracownik");
            Console.WriteLine("3) Mistrz Gry");
            Console.WriteLine("4) Oferta sklepu");
            Console.WriteLine("0) Wyjście");
            Console.Write("Wybierz opcję: ");

            switch (Console.ReadLine())
            {
                case "1": _customerMenu.Run(); break;
                case "2": _employeeMenu.Run(); break;
                case "3": _gameMasterMenu.Run(); break;
                case "4":
                    EmployeeMenu.ShowCatalog(_customerMenu.Sklep); // udostępniona funkcja katalogu
                    MenuHelpers.Pause();
                    break;
                case "0": return;
                default: MenuHelpers.InvalidChoice(); break;
            }
        }
    }
}
