using AutoMapper;
using Moq;
using Task_11.BLL.Interfaces.IRepository;
using Task_11.BLL.Entities;
using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Services.Tests
{
    [TestClass()]
    public class FinancialOperationServiceTests
    {
        private CancellationToken token;
        private Mock<IUnitOfWork> _unitOfWork;
        private Mock<IMapper> _mapper;
        private FinancialOperationService _financialOperationService;

        [TestInitialize]
        public void Setup()
        {
            token = CancellationToken.None;
            _unitOfWork = new Mock<IUnitOfWork>();
            _mapper = new Mock<IMapper>();
            _financialOperationService = new FinancialOperationService(_unitOfWork.Object, _mapper.Object);
        }

        [TestMethod()]
        public async Task Create_MapperThrowsException_ThrowsException()
        {
            //arrange
            var financialOperationDTO = new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test" };

            _mapper.Setup(m => m.Map<FinancialOperation>(financialOperationDTO))
                    .Throws(new Exception("Mapping error"));

            //act

            //assert
            await Assert.ThrowsExceptionAsync<Exception>(() => _financialOperationService.Create(financialOperationDTO, token));

            _unitOfWork.Verify(uow => uow.FinancialOperation.CreateAsync(It.IsAny<FinancialOperation>(), token), Times.Never);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Never);
        }

        [TestMethod()]
        public async Task Create_SaveAsyncReturnsZero_ReturnsFalse()
        {
            //arrange
            var financialOperationDTO = new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test" };
            var financialOperation = new FinancialOperation { Id = 0, Amount = 300, TransactionsTypeId = 3, Description = "Test" };

            _mapper.Setup(m => m.Map<FinancialOperation>(financialOperationDTO))
                    .Returns(financialOperation);
            _unitOfWork.Setup(uow => uow.FinancialOperation.CreateAsync(financialOperation, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(0);

            //act
            var result = await _financialOperationService.Create(financialOperationDTO, token);

            //assert
            Assert.IsFalse(result);

            _unitOfWork.Verify(uow => uow.FinancialOperation.CreateAsync(financialOperation, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [TestMethod()]
        public async Task Create_ValidFinancialOperation_ReturnsTrue()
        {
            // //arrange
            var financialOperationDTO = new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test" };
            var financialOperation = new FinancialOperation { Id = 0, Amount = 300, TransactionsTypeId = 3, Description = "Test" };

            _mapper.Setup(m => m.Map<FinancialOperation>(financialOperationDTO))
                    .Returns(financialOperation);
            _unitOfWork.Setup(uow => uow.FinancialOperation.CreateAsync(financialOperation, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(1);

            //act
            var result = await _financialOperationService.Create(financialOperationDTO, token);

            //assert
            Assert.IsTrue(result);

            _unitOfWork.Verify(uow => uow.FinancialOperation.CreateAsync(financialOperation, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [TestMethod()]
        public async Task Delete_FinancialOperationNotFound_ThrowsKeyNotFoundException()
        {
            //arrange
            int id = 99;

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetByIdAsync(id, token))
                        .ReturnsAsync((FinancialOperation)null);

            //act

            //assert
            await Assert.ThrowsExceptionAsync<KeyNotFoundException>(() => _financialOperationService.Delete(id, token));

            _unitOfWork.Verify(uow => uow.FinancialOperation.GetByIdAsync(id, token), Times.Once);
            _unitOfWork.Verify(uow => uow.FinancialOperation.DeleteAsync(It.IsAny<FinancialOperation>(), token), Times.Never);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Never);
        }

        [TestMethod()]
        public async Task Delete_SaveAsyncReturnsZero_ReturnsFalse()
        {
            //arrange
            int id = 3;
            var financialOperation = new FinancialOperation { Id = 0, Amount = 300, TransactionsTypeId = 3, Description = "Test" };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetByIdAsync(id, token))
                        .ReturnsAsync(financialOperation);
            _unitOfWork.Setup(uow => uow.FinancialOperation.DeleteAsync(financialOperation, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(0);

            //act
            var result = await _financialOperationService.Delete(id, token);

            //assert
            Assert.IsFalse(result);

            _unitOfWork.Verify(uow => uow.FinancialOperation.GetByIdAsync(id, token), Times.Once);
            _unitOfWork.Verify(uow => uow.FinancialOperation.DeleteAsync(financialOperation, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [TestMethod()]
        public async Task Delete_Success_ReturnsTrue()
        {
            //arrange
            int id = 3;
            var financialOperation = new FinancialOperation { Id = 0, Amount = 300, TransactionsTypeId = 3, Description = "Test" };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetByIdAsync(id, token))
                        .ReturnsAsync(financialOperation);
            _unitOfWork.Setup(uow => uow.FinancialOperation.DeleteAsync(financialOperation, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(1);

            //act
            var result = await _financialOperationService.Delete(id, token);

            //assert
            Assert.IsTrue(result);

            _unitOfWork.Verify(uow => uow.FinancialOperation.GetByIdAsync(id, token), Times.Once);
            _unitOfWork.Verify(uow => uow.FinancialOperation.DeleteAsync(financialOperation, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [TestMethod()]
        public async Task GetAll_ReturnsFinancialOperationDTOs()
        {
            //arrange
            var financialOperations = new List<FinancialOperation>
            {
                new FinancialOperation { Id = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test" },
                new FinancialOperation { Id = 2, Amount = 1000, TransactionsTypeId = 2, Description = "Test" },
                new FinancialOperation { Id = 3, Amount = 500, TransactionsTypeId = 1, Description = "Test" },
            };

            var financialOperationDTOs = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test" },
                new FinancialOperationDTO { OperationId = 2, Amount = 1000, TransactionsTypeId = 2, Description = "Test" },
                new FinancialOperationDTO { OperationId = 3, Amount = 500, TransactionsTypeId = 1, Description = "Test" },
            };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllAsync(token))
                        .ReturnsAsync(financialOperations);
            _mapper.Setup(m => m.Map<IEnumerable<FinancialOperationDTO>>(financialOperations))
                    .Returns(financialOperationDTOs);

            //act
            var result = await _financialOperationService.GetAll(token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllAsync(token), Times.Once);

            Assert.AreEqual(financialOperations.Count, result.Count());
        }

        [TestMethod()]
        public async Task GetAll_NoTypes_ReturnsEmptyList()
        {
            //arrange
            var financialOperations = new List<FinancialOperation>();
            var financialOperationsDTO = new List<FinancialOperationDTO>();

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllAsync(token))
                        .ReturnsAsync(financialOperations);
            _mapper.Setup(m => m.Map<IEnumerable<FinancialOperationDTO>>(financialOperations))
                    .Returns(financialOperationsDTO);

            //act
            var result = await _financialOperationService.GetAll(token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllAsync(token), Times.Once);

            Assert.AreEqual(0, result.Count());
        }

        [TestMethod()]
        public async Task GetById_FinancialOperationNotFound_ThrowsKeyNotFoundException()
        {
            //arrange
            int id = 99;

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetByIdAsync(id, token))
                        .ReturnsAsync((FinancialOperation)null);

            //act

            //assert
            await Assert.ThrowsExceptionAsync<KeyNotFoundException>(() => _financialOperationService.GetById(id, token));

            _unitOfWork.Verify(uow => uow.FinancialOperation.GetByIdAsync(id, token), Times.Once);
        }

        [TestMethod()]
        public async Task GetById_Success_ReturnsFinancialOperation()
        {
            //arrange
            int id = 3;
            var financialOperation = new FinancialOperation { Id = 0, Amount = 300, TransactionsTypeId = 3, Description = "Test" };
            var financialOperationDTO = new FinancialOperationDTO { OperationId = 0, Amount = 300, TransactionsTypeId = 3, Description = "Test" };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetByIdAsync(id, token))
                        .ReturnsAsync(financialOperation);
            _mapper.Setup(m => m.Map<FinancialOperationDTO>(financialOperation))
                    .Returns(financialOperationDTO);

            //act
            var result = await _financialOperationService.GetById(id, token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetByIdAsync(id, token), Times.Once);

            Assert.IsNotNull(result);
            Assert.AreEqual(financialOperation.Id, result.OperationId);
            Assert.AreEqual(financialOperation.Amount, result.Amount);
            Assert.AreEqual(financialOperation.TransactionsTypeId, result.TransactionsTypeId);
        }

        [TestMethod()]
        public async Task GetAllByDate_ReturnsFinancialOperationDTOs()
        {
            //arrange
            var date = DateTime.Today;

            var financialOperations = new List<FinancialOperation>
            {
                new FinancialOperation { Id = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test", OperationDate = DateTime.Today },
                new FinancialOperation { Id = 3, Amount = 500, TransactionsTypeId = 1, Description = "Test", OperationDate = DateTime.Today },
            };

            var financialOperationDTOs = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test", OperationDate = DateTime.Today },
                new FinancialOperationDTO { OperationId = 3, Amount = 500, TransactionsTypeId = 1, Description = "Test", OperationDate = DateTime.Today },
            };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllByDateAsync(date, token))
                        .ReturnsAsync(financialOperations);
            _mapper.Setup(m => m.Map<IEnumerable<FinancialOperationDTO>>(financialOperations))
                    .Returns(financialOperationDTOs);

            //act
            var result = await _financialOperationService.GetAllByDate(date, token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllByDateAsync(date, token), Times.Once);

            Assert.AreEqual(2, result.Count());
        }

        [TestMethod()]
        public async Task GetAllByDate_FinancialOperationNotFound_ThrowsKeyNotFoundException()
        {
            //arrange
            var date = DateTime.Today;

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllByDateAsync(date, token))
                        .ReturnsAsync((IEnumerable<FinancialOperation>)null);

            //act

            //assert
            await Assert.ThrowsExceptionAsync<KeyNotFoundException>(() => _financialOperationService.GetAllByDate(date, token));

            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllByDateAsync(date, token), Times.Once);
        }

        [TestMethod()]
        public async Task Update_FinancialOperationNotFound_ThrowsKeyNotFoundException()
        {
            //arrange
            var financialOperationDTO = new FinancialOperationDTO { OperationId = 56, Amount = 300, TransactionsTypeId = 3, Description = "Test" };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetByIdAsync(financialOperationDTO.OperationId, token))
                        .ReturnsAsync((FinancialOperation)null);

            //act

            //assert
            await Assert.ThrowsExceptionAsync<KeyNotFoundException>(() => _financialOperationService.Update(financialOperationDTO, token));

            _unitOfWork.Verify(uow => uow.FinancialOperation.GetByIdAsync(financialOperationDTO.OperationId, token), Times.Once);
            _unitOfWork.Verify(uow => uow.FinancialOperation.UpdateAsync(It.IsAny<FinancialOperation>(), token), Times.Never);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Never);
        }

        [TestMethod()]
        public async Task Update_SaveAsyncReturnsZero_ReturnsFalse()
        {
            //arrange
            var financialOperationDTO = new FinancialOperationDTO { OperationId = 3, Amount = 300, TransactionsTypeId = 3, Description = "Test" };
            var financialOperation = new FinancialOperation { Id = 3, Amount = 300, TransactionsTypeId = 3, Description = "Test" };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetByIdAsync(financialOperationDTO.OperationId, token))
                        .ReturnsAsync(financialOperation);
            _mapper.Setup(mapper => mapper.Map<FinancialOperation>(financialOperationDTO))
                    .Returns(financialOperation);
            _unitOfWork.Setup(uow => uow.FinancialOperation.UpdateAsync(financialOperation, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(0);

            //act
            var result = await _financialOperationService.Update(financialOperationDTO, token);

            //assert
            Assert.IsFalse(result);

            _unitOfWork.Verify(uow => uow.FinancialOperation.GetByIdAsync(financialOperationDTO.OperationId, token), Times.Once);
            _unitOfWork.Verify(uow => uow.FinancialOperation.UpdateAsync(financialOperation, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [TestMethod()]
        public async Task Update_Success_ReturnsTrue()
        {
            //arrange

            var financialOperationDTO = new FinancialOperationDTO { OperationId = 3, Amount = 300, TransactionsTypeId = 3, Description = "Test" };
            var financialOperation = new FinancialOperation { Id = 3, Amount = 300, TransactionsTypeId = 3, Description = "Test" };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetByIdAsync(financialOperationDTO.OperationId, token))
                        .ReturnsAsync(financialOperation);
            _mapper.Setup(mapper => mapper.Map<FinancialOperation>(financialOperationDTO))
                    .Returns(financialOperation);
            _unitOfWork.Setup(uow => uow.FinancialOperation.UpdateAsync(financialOperation, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(1);

            //act
            var result = await _financialOperationService.Update(financialOperationDTO, token);

            //assert
            Assert.IsTrue(result);

            _unitOfWork.Verify(uow => uow.FinancialOperation.GetByIdAsync(financialOperationDTO.OperationId, token), Times.Once);
            _unitOfWork.Verify(uow => uow.FinancialOperation.UpdateAsync(financialOperation, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [TestMethod()]
        public async Task FinancialOperationExist_FinancialOperationNotFound_ReturnsFalse()
        {
            //arrange
            int id = 99;

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetByIdAsync(id, token))
                        .ReturnsAsync((FinancialOperation)null);

            //act
            var result = await _financialOperationService.FinancialOperationExist(id, token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetByIdAsync(id, token), Times.Once);

            Assert.IsFalse(result);
        }

        [TestMethod()]
        public async Task FinancialOperationExist_FinancialOperationExists_ReturnsTrue()
        {
            //arrange
            int id = 3;
            var financialOperation = new FinancialOperation { Id = 3, Amount = 300, TransactionsTypeId = 3, Description = "Test" };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetByIdAsync(id, token))
                        .ReturnsAsync(financialOperation);

            //act
            var result = await _financialOperationService.FinancialOperationExist(id, token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetByIdAsync(id, token), Times.Once);

            Assert.IsTrue(result);
        }

        [TestMethod()]
        public async Task GetAllIsIncomeForDate_ReturnsIncomeOperations()
        {
            //arrange
            var date = DateTime.Today;
            bool isIncome = true;

            var financialOperations = new List<FinancialOperation>
            {
                new FinancialOperation { Id = 1, Amount = 300, TransactionsTypeId = 3, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true }},
                new FinancialOperation { Id = 2, Amount = 1000, TransactionsTypeId = 2, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = false } },
                new FinancialOperation { Id = 3, Amount = 500, TransactionsTypeId = 1, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true }  },
            };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllByDateAsync(date, token))
                        .ReturnsAsync(financialOperations);
            _mapper.Setup(m => m.Map<IEnumerable<FinancialOperationDTO>>(It.IsAny<IEnumerable<FinancialOperation>>()))
                       .Returns((IEnumerable<FinancialOperation> operations) =>
                           operations.Select(o => new FinancialOperationDTO
                           {
                               OperationId = o.Id,
                               Amount = o.Amount,
                               TransactionsTypeId = o.TransactionsTypeId,
                               OperationDate = o.OperationDate
                           }));

            //act
            var result = await _financialOperationService.GetAllIsIncomeForDate(date, isIncome, token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllByDateAsync(date, token), Times.Once);

            Assert.AreEqual(2, result.Count());
        }

        [TestMethod()]
        public async Task GetAllIsIncomeForDate_ReturnsExpenseOperations()
        {
            //arrange
            var date = DateTime.Today;
            bool isIncome = false;

            var financialOperations = new List<FinancialOperation>
            {
                new FinancialOperation { Id = 1, Amount = 300, TransactionsTypeId = 3, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = false }},
                new FinancialOperation { Id = 2, Amount = 1000, TransactionsTypeId = 2, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true } },
                new FinancialOperation { Id = 3, Amount = 500, TransactionsTypeId = 1, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = false }  },
            };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllByDateAsync(date, token))
                        .ReturnsAsync(financialOperations);
            _mapper.Setup(m => m.Map<IEnumerable<FinancialOperationDTO>>(It.IsAny<IEnumerable<FinancialOperation>>()))
                       .Returns((IEnumerable<FinancialOperation> operations) =>
                           operations.Select(o => new FinancialOperationDTO
                           {
                               OperationId = o.Id,
                               Amount = o.Amount,
                               TransactionsTypeId = o.TransactionsTypeId,
                               OperationDate = o.OperationDate
                           }));

            //act
            var result = await _financialOperationService.GetAllIsIncomeForDate(date, isIncome, token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllByDateAsync(date, token), Times.Once);

            Assert.AreEqual(2, result.Count());
        }

        [TestMethod()]
        public async Task GetAllIsIncomeForDate_NoOperations_ReturnsEmptyList()
        {
            //arrange
            var date = DateTime.Today;
            bool isIncome = false;

            var financialOperations = new List<FinancialOperation>
            {
                new FinancialOperation { Id = 1, Amount = 300, TransactionsTypeId = 3, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true }},
                new FinancialOperation { Id = 2, Amount = 1000, TransactionsTypeId = 2, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true } },
                new FinancialOperation { Id = 3, Amount = 500, TransactionsTypeId = 1, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true }  },
            };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllByDateAsync(date, token))
                        .ReturnsAsync(financialOperations);
            _mapper.Setup(m => m.Map<IEnumerable<FinancialOperationDTO>>(It.IsAny<IEnumerable<FinancialOperation>>()))
                       .Returns((IEnumerable<FinancialOperation> operations) =>
                           operations.Select(o => new FinancialOperationDTO
                           {
                               OperationId = o.Id,
                               Amount = o.Amount,
                               TransactionsTypeId = o.TransactionsTypeId,
                               OperationDate = o.OperationDate
                           }));

            //act
            var result = await _financialOperationService.GetAllIsIncomeForDate(date, isIncome, token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllByDateAsync(date, token), Times.Once);

            Assert.AreEqual(0, result.Count());
        }

        [TestMethod()]
        public async Task GetAllByPeriod_ReturnsFinancialOperationDTOs()
        {
            //arrange
            var startDate = new DateTime(2024,01,01);
            var endDate = DateTime.Today;   

            var financialOperations = new List<FinancialOperation>
            {
                new FinancialOperation { Id = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test", OperationDate = DateTime.Today },
                new FinancialOperation { Id = 3, Amount = 500, TransactionsTypeId = 1, Description = "Test", OperationDate = new DateTime(2024,01,11) },
            };

            var financialOperationDTOs = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test", OperationDate = DateTime.Today },
                new FinancialOperationDTO { OperationId = 3, Amount = 500, TransactionsTypeId = 1, Description = "Test", OperationDate = new DateTime(2024,01,11) },
            };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token))
                        .ReturnsAsync(financialOperations);
            _mapper.Setup(m => m.Map<IEnumerable<FinancialOperationDTO>>(financialOperations))
                    .Returns(financialOperationDTOs);

            //act
            var result = await _financialOperationService.GetAllByPeriod(startDate, endDate, token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token), Times.Once);

            Assert.AreEqual(2, result.Count());
        }

        [TestMethod()]
        public async Task GetAllByPeriod_FinancialOperationNotFound_ThrowsKeyNotFoundException()
        {
            //arrange
            var startDate = new DateTime(2024, 01, 01);
            var endDate = DateTime.Today;

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token))
                        .ReturnsAsync((IEnumerable<FinancialOperation>)null);

            //act

            //assert
            await Assert.ThrowsExceptionAsync<KeyNotFoundException>(() => _financialOperationService.GetAllByPeriod(startDate, endDate, token));

            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token), Times.Once);
        }

        [TestMethod()]
        public async Task GetAllIsIncomeForPeriod_ReturnsIncomeOperations()
        {
            //arrange
            var startDate = new DateTime(2024, 01, 01);
            var endDate = DateTime.Today;
            bool isIncome = true;

            var financialOperations = new List<FinancialOperation>
            {
                new FinancialOperation { Id = 1, Amount = 300, TransactionsTypeId = 3, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true }},
                new FinancialOperation { Id = 2, Amount = 1000, TransactionsTypeId = 2, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = false } },
                new FinancialOperation { Id = 3, Amount = 500, TransactionsTypeId = 1, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true }  },
            };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token))
                        .ReturnsAsync(financialOperations);
            _mapper.Setup(m => m.Map<IEnumerable<FinancialOperationDTO>>(It.IsAny<IEnumerable<FinancialOperation>>()))
                       .Returns((IEnumerable<FinancialOperation> operations) =>
                           operations.Select(o => new FinancialOperationDTO
                           {
                               OperationId = o.Id,
                               Amount = o.Amount,
                               TransactionsTypeId = o.TransactionsTypeId,
                               OperationDate = o.OperationDate
                           }));

            //act
            var result = await _financialOperationService.GetAllIsIncomeForPeriod(startDate, endDate, isIncome, token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token), Times.Once);

            Assert.AreEqual(2, result.Count());
        }

        [TestMethod()]
        public async Task GetAllIsIncomeForPeriod_ReturnsExpenseOperations()
        {
            //arrange
            var startDate = new DateTime(2024, 01, 01);
            var endDate = DateTime.Today;
            bool isIncome = false;

            var financialOperations = new List<FinancialOperation>
            {
                new FinancialOperation { Id = 1, Amount = 300, TransactionsTypeId = 3, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = false }},
                new FinancialOperation { Id = 2, Amount = 1000, TransactionsTypeId = 2, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true } },
                new FinancialOperation { Id = 3, Amount = 500, TransactionsTypeId = 1, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = false }  },
            };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token))
                      .ReturnsAsync(financialOperations);
            _mapper.Setup(m => m.Map<IEnumerable<FinancialOperationDTO>>(It.IsAny<IEnumerable<FinancialOperation>>()))
                       .Returns((IEnumerable<FinancialOperation> operations) =>
                           operations.Select(o => new FinancialOperationDTO
                           {
                               OperationId = o.Id,
                               Amount = o.Amount,
                               TransactionsTypeId = o.TransactionsTypeId,
                               OperationDate = o.OperationDate
                           }));

            //act
            var result = await _financialOperationService.GetAllIsIncomeForPeriod(startDate, endDate, isIncome, token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token), Times.Once);

            Assert.AreEqual(2, result.Count());
        }

        [TestMethod()]
        public async Task GetAllIsIncomeForPeriod_NoOperations_ReturnsEmptyList()
        {
            //arrange
            var startDate = new DateTime(2024, 01, 01);
            var endDate = DateTime.Today;
            bool isIncome = false;

            var financialOperations = new List<FinancialOperation>
            {
                new FinancialOperation { Id = 1, Amount = 300, TransactionsTypeId = 3, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true }},
                new FinancialOperation { Id = 2, Amount = 1000, TransactionsTypeId = 2, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true } },
                new FinancialOperation { Id = 3, Amount = 500, TransactionsTypeId = 1, OperationDate = DateTime.Today, TransactionsType = new TransactionsType{ IsIncome = true }  },
            };

            _unitOfWork.Setup(uow => uow.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token))
                      .ReturnsAsync(financialOperations);
            _mapper.Setup(m => m.Map<IEnumerable<FinancialOperationDTO>>(It.IsAny<IEnumerable<FinancialOperation>>()))
                       .Returns((IEnumerable<FinancialOperation> operations) =>
                           operations.Select(o => new FinancialOperationDTO
                           {
                               OperationId = o.Id,
                               Amount = o.Amount,
                               TransactionsTypeId = o.TransactionsTypeId,
                               OperationDate = o.OperationDate
                           }));

            //act
            var result = await _financialOperationService.GetAllIsIncomeForPeriod(startDate, endDate, isIncome, token);

            //assert
            _unitOfWork.Verify(uow => uow.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token), Times.Once);

            Assert.AreEqual(0, result.Count());
        }
    }
}