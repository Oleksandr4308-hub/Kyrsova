using System;
using System.Collections.Generic;
using System.Linq;
using BLL.Interfaces;
using BLL.Models;
using DAL.Interfaces;
using DAL.Entities;
using BLL.Mappers;

namespace BLL.Services;
public class WorkerService : IWorkerService
{
    private readonly IRepository<Worker> _workers;
    private readonly IRepository<Project> _projects;
    private readonly IRepository<Position> _positions;
    private readonly IRepository<Department> _departments;

    public WorkerService(IRepository<Worker> workers, IRepository<Project> projects, IRepository<Position> positions, IRepository<Department> departments)
    {
        _workers = workers;
        _projects = projects;
        _positions = positions;
        _departments = departments;
    }

    public void AddWorker(WorkerModel worker)
    {
        if (worker == null) throw new ArgumentNullException(nameof(worker));
        var e = worker.ToEntity();
        _workers.Add(e);
        _workers.Save();
    }

    public void DeleteWorker(int id)
    {
        _workers.Delete(id);
        _workers.Save();
    }

    public void UpdateWorker(WorkerModel worker)
    {
        if (worker == null) throw new ArgumentNullException(nameof(worker));
        _workers.Update(worker.ToEntity());
        _workers.Save();
    }

    public WorkerModel? GetWorker(int id)
    {
        var w = _workers.GetById(id);
        if (w == null) return null;
        var model = w.ToModel();

        var dept = _departments.GetById(w.DepartmentId);
        var pos = _positions.GetById(w.PositionId);
        model.DepartmentName = dept?.Name ?? "";
        model.PositionName = pos?.Title ?? "";

        return model;
    }

    public IEnumerable<WorkerModel> GetAllWorkers()
    {
        var positions = _positions.GetAll().ToDictionary(p => p.Id, p => p.Title);
        var departments = _departments.GetAll().ToDictionary(d => d.Id, d => d.Name);

        return _workers.GetAll().Select(w =>
        {
            var m = w.ToModel();
            m.PositionName = positions.ContainsKey(w.PositionId) ? positions[w.PositionId] : "";
            m.DepartmentName = departments.ContainsKey(w.DepartmentId) ? departments[w.DepartmentId] : "";
            return m;
        });
    }

    public IEnumerable<WorkerModel> GetAllWorkersSortedByName() => GetAllWorkers().OrderBy(w => w.FirstName);

    public IEnumerable<WorkerModel> GetAllWorkersSortedByLastName() => GetAllWorkers().OrderBy(w => w.LastName);

    public IEnumerable<WorkerModel> GetAllWorkersSortedByPositionSalary()
    {
        var posSalary = _positions.GetAll().ToDictionary(p => p.Id, p => p.Salary);
        return GetAllWorkers().OrderByDescending(w => posSalary.ContainsKey(w.PositionId) ? posSalary[w.PositionId] : 0m);
    }

    public IEnumerable<ProjectModel> GetWorkerProjects(int workerId)
    {
        var w = _workers.GetById(workerId);
        if (w == null) return Enumerable.Empty<ProjectModel>();
        return _projects.GetAll().Where(p => w.ProjectIds.Contains(p.Id)).Select(p => p.ToModel());
    }

    public IEnumerable<WorkerModel> SearchWorkers(string keyword)
    {
        keyword = keyword?.ToLower() ?? "";
        return GetAllWorkers().Where(w =>
            w.FirstName.ToLower().Contains(keyword) ||
            w.LastName.ToLower().Contains(keyword) ||
            w.SalaryAccountNumber.ToLower().Contains(keyword) ||
            w.DepartmentName.ToLower().Contains(keyword) ||
            w.PositionName.ToLower().Contains(keyword));
    }

    public IEnumerable<WorkerModel> AdvancedSearch(string lastName, string salaryAccountNumber)
    {
        return GetAllWorkers().Where(w => (string.IsNullOrEmpty(lastName) || w.LastName == lastName)
                                       && (string.IsNullOrEmpty(salaryAccountNumber) || w.SalaryAccountNumber == salaryAccountNumber));
    }
}