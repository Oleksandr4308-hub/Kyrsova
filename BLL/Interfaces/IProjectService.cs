using BLL.Models;
namespace BLL.Interfaces;
public interface IProjectService
{
    void AddProject(ProjectModel p);
    ProjectModel? GetProject(int id);
    IEnumerable<ProjectModel> SearchProjects(string keyword);

    IEnumerable<ProjectModel> GetAllProjects();
    void UpdateProject(ProjectModel p);
    void DeleteProject(int id);
}
