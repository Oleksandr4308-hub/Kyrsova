using BLL.DTOs;
using BLL.Models;

namespace BLL.Mappers;

public static class DtoMappers
{
    public static WorkerDto ToDto(this WorkerModel m) => new()
    {
        Id = m.Id,
        FirstName = m.FirstName,
        LastName = m.LastName,
        SalaryAccountNumber = m.SalaryAccountNumber,
        DepartmentName = m.DepartmentName,
        PositionName = m.PositionName,
        WorkExperienceYears = m.WorkExperienceYears,
        ProjectIds = new List<int>(m.ProjectIds)
    };

    public static WorkerModel ToModel(this WorkerDto d) => new()
    {
        Id = d.Id,
        FirstName = d.FirstName,
        LastName = d.LastName,
        SalaryAccountNumber = d.SalaryAccountNumber,
        DepartmentName = d.DepartmentName,
        PositionName = d.PositionName,
        WorkExperienceYears = d.WorkExperienceYears,
        ProjectIds = new List<int>(d.ProjectIds)
    };


    public static DepartmentDto ToDto(this DepartmentModel m) => new()
    {
        Id = m.Id,
        Name = m.Name
    };
    public static DepartmentModel ToModel(this DepartmentDto d) => new()
    {
        Id = d.Id,
        Name = d.Name
    };

    public static PositionDto ToDto(this PositionModel m) => new()
    {
        Id = m.Id,
        Title = m.Title,
        Salary = m.Salary,
        WorkHours = m.WorkHours
    };
    public static PositionModel ToModel(this PositionDto d) => new()
    {
        Id = d.Id,
        Title = d.Title,
        Salary = d.Salary,
        WorkHours = d.WorkHours
    };

    public static ProjectDto ToDto(this ProjectModel m) => new()
    {
        Id = m.Id,
        Name = m.Name,
        Cost = m.Cost
    };
    public static ProjectModel ToModel(this ProjectDto d) => new()
    {
        Id = d.Id,
        Name = d.Name,
        Cost = d.Cost
    };
}