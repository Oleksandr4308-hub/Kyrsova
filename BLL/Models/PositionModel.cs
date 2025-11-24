namespace BLL.Models;
public class PositionModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Salary { get; set; }
    public int WorkHours { get; set; }
    public override string ToString()
    {
        return $"{Id}: Посада — {Title}, Зарплата: {Salary},  Робочі години: {WorkHours}";
    }
}
