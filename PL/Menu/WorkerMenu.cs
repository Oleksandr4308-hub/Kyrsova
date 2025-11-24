using PL.Utils;
using BLL.Interfaces;
using BLL.Models;

namespace PL.Menu;

public class WorkerMenu
{
    private readonly IWorkerService _workers;
    private readonly IDepartmentService _departments;
    private readonly IPositionService _positions;
    private readonly IProjectService _projects;

    public WorkerMenu(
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
            ConsolePrinter.PrintHeader("Меню робітників");
            Console.WriteLine("1. Показати всіх");
            Console.WriteLine("2. Додати");
            Console.WriteLine("3. Редагувати");
            Console.WriteLine("4. Видалити");
            Console.WriteLine("0. Назад");

            int choice = ConsoleReader.ReadInt("Ваш вибір: ");

            switch (choice)
            {
                case 1:
                    ShowAll();
                    break;
                case 2:
                    Add();
                    break;
                case 3:
                    Update();
                    break;
                case 4:
                    Delete();
                    break;
                case 0:
                    return;
            }
        }
    }

    private void ShowAll()
    {
        var list = _workers.GetAllWorkers();
        ConsolePrinter.PrintList(list);
    }

    private void Add()
    {
        var model = new WorkerModel
        {
            FirstName = ConsoleReader.ReadString("Ім'я: "),
            LastName = ConsoleReader.ReadString("Прізвище: "),
            SalaryAccountNumber = ConsoleReader.ReadString("Номер рахунку: "),
            DepartmentId = ConsoleReader.ReadInt("ID відділу: "),
            PositionId = ConsoleReader.ReadInt("ID посади: "),
            WorkExperienceYears = ConsoleReader.ReadInt("Стаж (років): "),
            ProjectIds = new List<int>()
        };
        _workers.AddWorker(model);
        ConsolePrinter.PrintMessage("Робітника додано!");
    }

    private void Update()
    {
        int id = ConsoleReader.ReadInt("ID робітника: ");
        var model = _workers.GetWorker(id);
        if (model == null) { ConsolePrinter.PrintMessage("Не знайдено!"); return; }
        model.FirstName = ConsoleReader.ReadString("Ім'я: ");
        model.LastName = ConsoleReader.ReadString("Прізвище: ");
        model.DepartmentId = ConsoleReader.ReadInt("Відділ: ");
        model.PositionId = ConsoleReader.ReadInt("Посада: ");
        model.WorkExperienceYears = ConsoleReader.ReadInt("Стаж: ");
        _workers.UpdateWorker(model);
        ConsolePrinter.PrintMessage("Оновлено!");
    }

    private void Delete()
    {
        int id = ConsoleReader.ReadInt("ID робітника: ");
        _workers.DeleteWorker(id);
        ConsolePrinter.PrintMessage("Видалено!");
    }
}