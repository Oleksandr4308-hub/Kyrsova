namespace BLL.DTOs;
public class WorkerDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string SalaryAccountNumber { get; set; } = "";
    public string DepartmentName { get; set; } = "";
    public string PositionName { get; set; } = "";
    public int WorkExperienceYears { get; set; }
    public List<int> ProjectIds { get; set; } = new();
}


public class DepartmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<int> WorkerIds { get; set; } = new();
}

public class PositionDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Salary { get; set; }
    public int WorkHours { get; set; }
    public List<int> WorkerIds { get; set; } = new();
}

public class ProjectDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Cost { get; set; }
    public List<int> WorkerIds { get; set; } = new();
}