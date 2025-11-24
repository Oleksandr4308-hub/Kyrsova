using BLL.Models;
using DAL.Entities;

namespace BLL.Mappers;
public static class WorkerMapper
{
    public static WorkerModel ToModel(this Worker e) => new()
    {
        Id = e.Id,
        FirstName = e.FirstName,
        LastName = e.LastName,
        SalaryAccountNumber = e.SalaryAccountNumber,
        DepartmentId = e.DepartmentId,
        PositionId = e.PositionId,
        WorkExperienceYears = e.WorkExperienceYears,
        ProjectIds = new List<int>(e.ProjectIds ?? Enumerable.Empty<int>())
    };
    public static Worker ToEntity(this WorkerModel m) => new()
    {
        Id = m.Id,
        FirstName = m.FirstName,
        LastName = m.LastName,
        SalaryAccountNumber = m.SalaryAccountNumber,
        DepartmentId = m.DepartmentId,
        PositionId = m.PositionId,
        WorkExperienceYears = m.WorkExperienceYears,
        ProjectIds = new List<int>(m.ProjectIds ?? new List<int>())
    };
}