using BLL.Interfaces;
using BLL.Models;
using PL.Utils;

namespace PL.Menu;

public class ProjectMenu
{
    private readonly IProjectService _projects;

    public ProjectMenu(IProjectService projects)
    {
        _projects = projects;
    }

    public void Show()
    {
        while (true)
        {
            ConsolePrinter.PrintHeader("Меню проектів");
            Console.WriteLine("1. Показати всі");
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
        var list = _projects.GetAllProjects();
        ConsolePrinter.PrintList(list);
    }

    private void Add()
    {
        var model = new ProjectModel
        {
            Name = ConsoleReader.ReadString("Назва проекту: "),
            Cost = ConsoleReader.ReadDecimal("Вартість: ")
        };
        _projects.AddProject(model);
        ConsolePrinter.PrintMessage("Проект додано!");
    }

    private void Update()
    {
        int id = ConsoleReader.ReadInt("ID проекту: ");
        var model = _projects.GetProject(id);
        if (model == null) { ConsolePrinter.PrintMessage("Не знайдено!"); return; }
        model.Name = ConsoleReader.ReadString("Нова назва проекту: ");
        model.Cost = ConsoleReader.ReadDecimal("Нова вартість: ");
        _projects.UpdateProject(model);
        ConsolePrinter.PrintMessage("Оновлено!");
    }

    private void Delete()
    {
        int id = ConsoleReader.ReadInt("ID проекту: ");
        _projects.DeleteProject(id);
        ConsolePrinter.PrintMessage("Видалено!");
    }
}