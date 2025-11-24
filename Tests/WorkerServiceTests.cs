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
    public class WorkerServiceTests
    {
        private Mock<IRepository<Worker>> _workerRepo;
        private Mock<IRepository<Project>> _projectRepo;
        private Mock<IRepository<Position>> _positionRepo;
        private Mock<IRepository<Department>> _departmentRepo;

        private WorkerService _service;

        [TestInitialize]
        public void Setup()
        {
            _workerRepo = new Mock<IRepository<Worker>>();
            _projectRepo = new Mock<IRepository<Project>>();
            _positionRepo = new Mock<IRepository<Position>>();
            _departmentRepo = new Mock<IRepository<Department>>();

            _service = new WorkerService(
                _workerRepo.Object,
                _projectRepo.Object,
                _positionRepo.Object,
                _departmentRepo.Object
            );
        }

        [TestMethod]
        public void AddWorker_ShouldCallAdd()
        {
            var m = new WorkerModel
            {
                Id = 1,
                FirstName = "A",
                LastName = "B",
                PositionId = 1,
                DepartmentId = 1,
                ProjectIds = new List<int>()
            };

            _service.AddWorker(m);

            _workerRepo.Verify(r => r.Add(It.IsAny<Worker>()), Times.Once);
            _workerRepo.Verify(r => r.Save(), Times.Once);
        }

        [TestMethod]
        public void GetWorker_ShouldReturnCorrectWorker()
        {
            _workerRepo.Setup(r => r.GetById(1))
                .Returns(new Worker(1, "A", "B", "11", 1, 1, 5, new List<int>()));

            _positionRepo.Setup(r => r.GetById(1))
                .Returns(new Position(1, "Dev", 2000, 160));

            _departmentRepo.Setup(r => r.GetById(1))
                .Returns(new Department(1, "IT"));

            var result = _service.GetWorker(1);

            Assert.IsNotNull(result);
            Assert.AreEqual("IT", result.DepartmentName);
            Assert.AreEqual("Dev", result.PositionName);
        }
    }
}