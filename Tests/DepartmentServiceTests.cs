using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using DAL.Interfaces;
using DAL.Entities;
using BLL.Services;
using BLL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Tests
{
    [TestClass]
    public class DepartmentServiceTests
    {
        private Mock<IRepository<Department>> _deptRepo;
        private Mock<IRepository<Worker>> _workerRepo;
        private Mock<IRepository<Project>> _projectRepo;
        private DepartmentService _service;

        [TestInitialize]
        public void Setup()
        {
            _deptRepo = new Mock<IRepository<Department>>();
            _workerRepo = new Mock<IRepository<Worker>>();
            _projectRepo = new Mock<IRepository<Project>>();

            _service = new DepartmentService(
                _deptRepo.Object,
                _workerRepo.Object,
                _projectRepo.Object
            );
        }

        [TestMethod]
        public void AddDepartment_ShouldCallRepositoryAdd()
        {
            var model = new DepartmentModel { Id = 1, Name = "IT" };

            _service.AddDepartment(model);

            _deptRepo.Verify(r => r.Add(It.IsAny<Department>()), Times.Once);
            _deptRepo.Verify(r => r.Save(), Times.Once);
        }

        [TestMethod]
        public void GetDepartment_ShouldReturnCorrectModel()
        {
            _deptRepo.Setup(r => r.GetById(1)).Returns(new Department(1, "IT"));

            var result = _service.GetDepartment(1);

            Assert.IsNotNull(result);
            Assert.AreEqual("IT", result.Name);
        }

        [TestMethod]
        public void GetWorkersInDepartment_ShouldReturnWorkers()
        {
            _deptRepo.Setup(r => r.GetAll()).Returns(new List<Department>
            {
                new Department(1,"IT")
            });

            _workerRepo.Setup(r => r.GetAll()).Returns(new List<Worker>
            {
                new Worker(1, "A","B","111",1,1,5,new List<int>())
            });

            var workers = _service.GetWorkersInDepartment("IT").ToList();

            Assert.AreEqual(1, workers.Count);
            Assert.AreEqual("IT", workers[0].DepartmentName);
        }
    }
}