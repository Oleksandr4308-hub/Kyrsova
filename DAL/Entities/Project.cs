using DAL.Entities;

public class Project : BaseEntity
{
    public Project() { }
    public Project(int id, string name, decimal cost)
    {
        Id = id;
        Name = name;
        Cost = cost;
    }

    public string Name { get; set; } = "";
    public decimal Cost { get; set; }
}
