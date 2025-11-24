namespace BLL.Models;

public class DepartmentModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public override string ToString()
    {
        return $"{Id}: Відділ — {Name}";
    }
}