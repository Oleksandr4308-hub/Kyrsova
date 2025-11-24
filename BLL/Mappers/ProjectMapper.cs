using DAL.Entities;
using BLL.Models;

namespace BLL.Mappers;
public static class ProjectMapper
{
    public static ProjectModel ToModel(this Project e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        Cost = e.Cost
    };
    public static Project ToEntity(this ProjectModel m) => new()
    {
        Id = m.Id,
        Name = m.Name,
        Cost = m.Cost
    };
}