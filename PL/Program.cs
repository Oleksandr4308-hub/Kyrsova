using BLL.Dependency;
using PL.Menu;

class Program
{
    static void Main()
    {
        string storagePath = Path.Combine(Environment.CurrentDirectory, "storage");

        var (workerService, deptService, posService, projService) =
            ServiceFactory.CreateServices(storagePath);

        var mainMenu = new MainMenu(workerService, deptService, posService, projService);
        mainMenu.Show();
    }
}