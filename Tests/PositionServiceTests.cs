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
    public class PositionServiceTests
    {
        private Mock<IRepository<Position>> _posRepo;
        private Mock<IRepository<Worker>> _workerRepo;
        private Mock<IRepository<Project>> _projectRepo;
        private PositionService _service;

        [TestInitialize]
        public void Setup()
        {
            _posRepo = new Mock<IRepository<Position>>();
            _workerRepo = new Mock<IRepository<Worker>>();
            _projectRepo = new Mock<IRepository<Project>>();
            _service = new PositionService(_posRepo.Object, _workerRepo.Object, _projectRepo.Object);
        }

        [TestMethod]
        public void AddPosition_ShouldSave()
        {
            var model = new PositionModel { Id = 1, Title = "Dev" };

            _service.AddPosition(model);

            _posRepo.Verify(r => r.Add(It.IsAny<Position>()), Times.Once);
            _posRepo.Verify(r => r.Save(), Times.Once);
        }

        [TestMethod]
        public void MostProfitableWorker_ShouldReturnCorrectWorker()
        {
            _posRepo.Setup(r => r.GetAll()).Returns(new List<Position>
            {
                new Position(1,"Dev",5000,160)
            });

            _workerRepo.Setup(r => r.GetAll()).Returns(new List<Worker>
            {
                new Worker(1,"A","B","001",0,1,5,new List<int>{1})
            });

            _projectRepo.Setup(r => r.GetAll()).Returns(new List<Project>
            {
                new Project(1,"Big",10000)
            });

            var result = _service.MostProfitableWorkerOnPosition("Dev");

            Assert.IsNotNull(result);
            Assert.AreEqual("A", result.FirstName);
        }
    }
}