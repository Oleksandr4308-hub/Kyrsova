using DAL.Entities;

public class Position : BaseEntity
{
    public Position() { }
    public Position(int id, string title, decimal salary, int workHours)
    {
        Id = id;
        Title = title;
        Salary = salary;
        WorkHours = workHours;
    }

    public string Title { get; set; } = "";
    public decimal Salary { get; set; }
    public int WorkHours { get; set; }
}