using DAL.Entities;

public class Department : BaseEntity
{
    public Department() { }
    public Department(int id, string name) { Id = id; Name = name; }

    public string Name { get; set; } = "";
}