namespace BLL.Models;
public class ProjectModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Cost { get; set; }
    public override string ToString()
    {
        return $"{Id}: Назва проекту: {Name}, Витрати: {Cost}";
    }
}