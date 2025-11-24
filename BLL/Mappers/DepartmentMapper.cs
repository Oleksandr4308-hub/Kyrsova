using DAL.Entities;
using BLL.Models;

namespace BLL.Mappers;

public static class DepartmentMapper
{
    public static DepartmentModel ToModel(this Department e) => new()
    {
        Id = e.Id,
        Name = e.Name
    };

    public static Department ToEntity(this DepartmentModel m) => new()
    {
        Id = m.Id,
        Name = m.Name
    };
}