using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using DAL.Interfaces;
using DAL.Entities;
using BLL.Services;
using BLL.Models;
using System.Collections.Generic;

namespace Tests
{
    [TestClass]
    public class ProjectServiceTests
    {
        private Mock<IRepository<Project>> _projectRepo;
        private ProjectService _service;

        [TestInitialize]
        public void Setup()
        {
            _projectRepo = new Mock<IRepository<Project>>();
            _service = new ProjectService(_projectRepo.Object);
        }

        [TestMethod]
        public void AddProject_ShouldSave()
        {
            var model = new ProjectModel { Id = 1, Name = "Test" };

            _service.AddProject(model);

            _projectRepo.Verify(r => r.Add(It.IsAny<Project>()), Times.Once);
            _projectRepo.Verify(r => r.Save(), Times.Once);
        }

        [TestMethod]
        public void SearchProjects_ShouldWork()
        {
            _projectRepo.Setup(r => r.GetAll()).Returns(new List<Project>
            {
                new Project(1,"Alpha",100),
                new Project(2,"Beta",200)
            });

            var result = _service.SearchProjects("alp");

            Assert.AreEqual(1, result.Count());
            Assert.AreEqual("Alpha", result.First().Name);
        }
    }
}