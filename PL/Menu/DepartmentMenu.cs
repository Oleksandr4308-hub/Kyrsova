using BLL.Interfaces;
using BLL.Models;
using PL.Utils;
using System.Text;

namespace PL.Menu;

public class DepartmentMenu
{
    private readonly IDepartmentService _departments;

    public DepartmentMenu(IDepartmentService departments)
    {
        _departments = departments;
    }

    public void Show()
    {
        while (true)
        {
            ConsolePrinter.PrintHeader("Меню відділів");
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
        var list = _departments.GetAllDepartments();
        ConsolePrinter.PrintList(list);
    }

    private void Add()
    {
        var model = new DepartmentModel
        {
            Name = ConsoleReader.ReadString("Назва відділу: ")
        };
        _departments.AddDepartment(model);
        ConsolePrinter.PrintMessage("Відділ додано!");
    }

    private void Update()
    {
        int id = ConsoleReader.ReadInt("ID відділу: ");
        var model = _departments.GetDepartment(id);
        if (model == null) { ConsolePrinter.PrintMessage("Не знайдено!"); return; }
        model.Name = ConsoleReader.ReadString("Нова назва відділу: ");
        _departments.UpdateDepartment(model);
        ConsolePrinter.PrintMessage("Оновлено!");
    }

    private void Delete()
    {
        int id = ConsoleReader.ReadInt("ID відділу: ");
        _departments.DeleteDepartment(id);
        ConsolePrinter.PrintMessage("Видалено!");
    }
}
