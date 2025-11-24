using PL.Utils;
using BLL.Interfaces;

namespace PL.Menu;

public class SearchMenu
{
    private readonly IWorkerService _workers;
    private readonly IDepartmentService _departments;
    private readonly IPositionService _positions;
    private readonly IProjectService _projects;

    public SearchMenu(
        IWorkerService workers,
        IDepartmentService departments,
        IPositionService positions,
        IProjectService projects)
    {
        _workers = workers;
        _departments = departments;
        _positions = positions;
        _projects = projects;
    }

    public void Show()
    {
        while (true)
        {
            ConsolePrinter.PrintHeader("Меню пошуку");
            Console.WriteLine("1. Робітник за прізвищем");
            Console.WriteLine("2. Відділ за назвою");
            Console.WriteLine("3. Посада за назвою");
            Console.WriteLine("4. Проект за назвою");
            Console.WriteLine("0. Назад");

            int choice = ConsoleReader.ReadInt("Ваш вибір: ");

            switch (choice)
            {
                case 1:
                    SearchWorkerByLastName();
                    break;
                case 2:
                    SearchDepartmentByName();
                    break;
                case 3:
                    SearchPositionByName();
                    break;
                case 4:
                    SearchProjectByName();
                    break;
                case 0:
                    return;
            }
        }
    }

    private void SearchWorkerByLastName()
    {
        string lastName = ConsoleReader.ReadString("Прізвище: ");
        var results = _workers.GetAllWorkers().Where(w => w.LastName.Contains(lastName, StringComparison.OrdinalIgnoreCase));
        ConsolePrinter.PrintList(results);
    }

    private void SearchDepartmentByName()
    {
        string name = ConsoleReader.ReadString("Назва: ");
        var results = _departments.GetAllDepartments().Where(d => d.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        ConsolePrinter.PrintList(results);
    }

    private void SearchPositionByName()
    {
        string name = ConsoleReader.ReadString("Назва: ");
        var results = _positions.Top5AttractivePositions().Where(p => p.Title.Contains(name, StringComparison.OrdinalIgnoreCase));
        ConsolePrinter.PrintList(results);
    }

    private void SearchProjectByName()
    {
        string name = ConsoleReader.ReadString("Назва: ");
        var results = _projects.GetAllProjects().Where(pr => pr.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        ConsolePrinter.PrintList(results);
    }
}