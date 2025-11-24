using BLL.Interfaces;
using BLL.Models;
using PL.Utils;

namespace PL.Menu;

public class PositionMenu
{
    private readonly IPositionService _positions;

    public PositionMenu(IPositionService positions)
    {
        _positions = positions;
    }

    public void Show()
    {
        while (true)
        {
            ConsolePrinter.PrintHeader("Меню посад");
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
        var list = _positions.GetAllPositions();
        ConsolePrinter.PrintList(list);
    }

    private void Add()
    {
        var model = new PositionModel
        {
            Title = ConsoleReader.ReadString("Назва посади: "),
            Salary = ConsoleReader.ReadDecimal("Зарплата: "),
            WorkHours = ConsoleReader.ReadInt("Годин/тиждень: ")
        };
        _positions.AddPosition(model);
        ConsolePrinter.PrintMessage("Посаду додано!");
    }

    private void Update()
    {
        int id = ConsoleReader.ReadInt("ID посади: ");
        var model = _positions.GetPosition(id);
        if (model == null) { ConsolePrinter.PrintMessage("Не знайдено!"); return; }
        model.Title = ConsoleReader.ReadString("Нова назва посади: ");
        model.Salary = ConsoleReader.ReadDecimal("Нова зарплата: ");
        model.WorkHours = ConsoleReader.ReadInt("Годин/тиждень: ");
        _positions.UpdatePosition(model);
        ConsolePrinter.PrintMessage("Оновлено!");
    }

    private void Delete()
    {
        int id = ConsoleReader.ReadInt("ID посади: ");
        _positions.DeletePosition(id);
        ConsolePrinter.PrintMessage("Видалено!");
    }
}