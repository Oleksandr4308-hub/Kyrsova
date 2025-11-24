using BLL.Interfaces;
using PL.Utils;
using System.Text;

namespace PL.Menu;

public class MainMenu
{
    private readonly IWorkerService _workerService;
    private readonly IDepartmentService _departmentService;
    private readonly IPositionService _positionService;
    private readonly IProjectService _projectService;

    public void Show()
    {
        Start();
    }
    public MainMenu(
        IWorkerService workerService,
        IDepartmentService departmentService,
        IPositionService positionService,
        IProjectService projectService)
    {
        _workerService = workerService;
        _departmentService = departmentService;
        _positionService = positionService;
        _projectService = projectService;
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
    }

    public void Start()
    {
        while (true)
        {
            ConsolePrinter.PrintHeader("Головне меню");
            Console.WriteLine("1. Робітники");
            Console.WriteLine("2. Відділи");
            Console.WriteLine("3. Посади");
            Console.WriteLine("4. Проекти");
            Console.WriteLine("5. Пошук");
            Console.WriteLine("0. Вихід");

            int choice = ConsoleReader.ReadInt("Ваш вибір: ");

            switch (choice)
            {
                case 1:
                    new WorkerMenu(_workerService, _departmentService, _positionService, _projectService).Show();
                    break;
                case 2:
                    new DepartmentMenu(_departmentService).Show();
                    break;
                case 3:
                    new PositionMenu(_positionService).Show();
                    break;
                case 4:
                    new ProjectMenu(_projectService).Show();
                    break;
                case 5:
                    new SearchMenu(_workerService, _departmentService, _positionService, _projectService).Show();
                    break;
                case 0:
                    return;
            }
        }
    }
}