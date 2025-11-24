using System;
using System.Collections.Generic;
using System.Linq;
using BLL.Interfaces;
using BLL.Models;
using DAL.Interfaces;
using DAL.Entities;
using BLL.Mappers;

namespace BLL.Services;
public class PositionService : IPositionService
{
    private readonly IRepository<Position> _positions;
    private readonly IRepository<Worker> _workers;
    private readonly IRepository<Project> _projects;

    public PositionService(IRepository<Position> positions, IRepository<Worker> workers, IRepository<Project> projects)
    {
        _positions = positions;
        _workers = workers;
        _projects = projects;
    }

    public void AddPosition(PositionModel p)
    {
        if (p == null) throw new ArgumentNullException(nameof(p));
        _positions.Add(p.ToEntity());
        _positions.Save();
    }

    public void UpdatePosition(PositionModel p)
    {
        if (p == null) throw new ArgumentNullException(nameof(p));
        _positions.Update(p.ToEntity());
        _positions.Save();
    }

    public PositionModel? GetPosition(int id) => _positions.GetById(id)?.ToModel();

    public IEnumerable<PositionModel> Top5AttractivePositions()
    {
        return _positions.GetAll()
            .OrderByDescending(p => p.WorkHours == 0 ? decimal.MaxValue : p.Salary / p.WorkHours)
            .Take(5)
            .Select(p => p.ToModel());
    }

    public WorkerModel? MostProfitableWorkerOnPosition(string positionName)
    {
        if (string.IsNullOrEmpty(positionName)) return null;

        var position = _positions.GetAll().FirstOrDefault(p => p.Title == positionName);
        if (position == null) return null;

        var workersOnPos = _workers.GetAll().Where(w => w.PositionId == position.Id).ToList();
        if (!workersOnPos.Any()) return null;

        var projects = _projects.GetAll().ToList();

        var best = workersOnPos
            .OrderByDescending(w =>
            {
                var sum = w.ProjectIds.Sum(id => projects.FirstOrDefault(p => p.Id == id)?.Cost ?? 0m);
                var denom = w.WorkExperienceYears == 0 ? 1 : w.WorkExperienceYears;
                return (double)(sum / denom);
            })
            .First();

        var model = best.ToModel();
        model.PositionName = position.Title;
        return model;
    }
    public IEnumerable<PositionModel> GetAllPositions()
    {
        return _positions.GetAll().Select(p => p.ToModel());
    }

    public void DeletePosition(int id)
    {
        _positions.Delete(id);
        _positions.Save();
    }
}