using System.Collections.Generic;
using System.Linq;
using BLL.Interfaces;
using BLL.Models;
using DAL.Interfaces;
using DAL.Entities;
using BLL.Mappers;

namespace BLL.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IRepository<Department> _departments;
    private readonly IRepository<Worker> _workers;
    private readonly IRepository<Project> _projects;

    public DepartmentService(IRepository<Department> departments, IRepository<Worker> workers, IRepository<Project> projects)
    {
        _departments = departments;
        _workers = workers;
        _projects = projects;
    }

    public void AddDepartment(DepartmentModel d)
    {
        if (d == null) throw new ArgumentNullException(nameof(d));
        _departments.Add(d.ToEntity());
        _departments.Save();
    }

    public void UpdateDepartment(DepartmentModel d)
    {
        if (d == null) throw new ArgumentNullException(nameof(d));
        _departments.Update(d.ToEntity());
        _departments.Save();
    }

    public DepartmentModel? GetDepartment(int id) => _departments.GetById(id)?.ToModel();

    private WorkerModel MapWorkerWithNames(Worker w)
    {
        var model = w.ToModel();
        var dept = _departments.GetById(w.DepartmentId);
        model.DepartmentName = dept?.Name ?? "";
        return model;
    }

    public IEnumerable<WorkerModel> GetWorkersInDepartment(string departmentName)
    {
        if (string.IsNullOrEmpty(departmentName)) return Enumerable.Empty<WorkerModel>();

        var dept = _departments.GetAll().FirstOrDefault(d => d.Name == departmentName);
        if (dept == null) return Enumerable.Empty<WorkerModel>();

        var workers = _workers.GetAll().Where(w => w.DepartmentId == dept.Id)
            .Select(w =>
            {
                var m = w.ToModel();
                m.DepartmentName = dept.Name;
                return m;
            });

        return workers;
    }

    public IEnumerable<WorkerModel> GetWorkersInDepartmentSortedByPosition(string departmentName)
    {
        var workers = GetWorkersInDepartment(departmentName);
        return workers.OrderBy(w => w.PositionName);
    }

    public IEnumerable<WorkerModel> GetWorkersInDepartmentSortedByProjectCost(string departmentName)
    {
        var dept = _departments.GetAll().FirstOrDefault(d => d.Name == departmentName);
        if (dept == null) return Enumerable.Empty<WorkerModel>();

        var projects = _projects.GetAll().ToList();

        var workers = _workers.GetAll().Where(w => w.DepartmentId == dept.Id)
            .Select(w =>
            {
                var m = w.ToModel();
                m.DepartmentName = dept.Name;
                m.PositionName = "";
                return m;
            });

        return workers
            .OrderByDescending(w => w.ProjectIds.Sum(id => projects.FirstOrDefault(p => p.Id == id)?.Cost ?? 0m));
    }


    public IEnumerable<DepartmentModel> GetAllDepartments()
    {
        return _departments.GetAll().Select(d => d.ToModel());
    }

    public void DeleteDepartment(int id)
    {
        _departments.Delete(id);
        _departments.Save();
    }

}