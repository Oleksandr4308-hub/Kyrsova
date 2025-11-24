using DAL.Entities;

public class Worker : BaseEntity
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string SalaryAccountNumber { get; set; } = "";
    public int DepartmentId { get; set; }
    public int PositionId { get; set; }
    public int WorkExperienceYears { get; set; }
    public List<int> ProjectIds { get; set; } = new();

    public Worker() { }
    public Worker(int id, string firstName, string lastName, string salaryAccountNumber, int departmentId, int positionId, int workExperienceYears, List<int>? projectIds = null)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        SalaryAccountNumber = salaryAccountNumber;
        DepartmentId = departmentId;
        PositionId = positionId;
        WorkExperienceYears = workExperienceYears;
        ProjectIds = projectIds ?? new List<int>();
    }
}