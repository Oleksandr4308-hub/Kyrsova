using DAL.Entities;
using BLL.Models;

namespace BLL.Mappers;

public static class PositionMapper
{
    public static PositionModel ToModel(this Position e) => new()
    {
        Id = e.Id,
        Title = e.Title,
        Salary = e.Salary,
        WorkHours = e.WorkHours
    };
    public static Position ToEntity(this PositionModel m) => new()
    {
        Id = m.Id,
        Title = m.Title,
        Salary = m.Salary,
        WorkHours = m.WorkHours
    };
}