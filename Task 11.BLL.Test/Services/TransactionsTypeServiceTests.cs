using Task_11.BLL.Interfaces.IRepository;
using Moq;
using AutoMapper;
using Task_11.BLL.Models.DTO;
using Task_11.BLL.Entities;

namespace Task_11.BLL.Services.Tests
{
    [TestClass()]
    public class TransactionsTypeServiceTests
    {
        private CancellationToken token;
        private Mock<IUnitOfWork> _unitOfWork;
        private Mock<IMapper> _mapper;
        private TransactionsTypeService _transactionsTypeService;

        [TestInitialize]
        public void Setup()
        {
            token = CancellationToken.None;
            _unitOfWork = new Mock<IUnitOfWork>();
            _mapper = new Mock<IMapper>();
            _transactionsTypeService = new TransactionsTypeService(_unitOfWork.Object, _mapper.Object);
        }

        [TestMethod()]
        public async Task Create_MapperThrowsException_ThrowsException()
        {
            //arrange
            var transactionsTypeDTO = new TransactionsTypeDTO { TypeId = 1, Name = "Зарплата", IsIncome = true };

            _mapper.Setup(m => m.Map<TransactionsType>(transactionsTypeDTO))
                    .Throws(new Exception("Mapping error"));

            //act

            //assert
            await Assert.ThrowsExceptionAsync<Exception>(() => _transactionsTypeService.Create(transactionsTypeDTO, token));

            _unitOfWork.Verify(uow => uow.TransactionsType.CreateAsync(It.IsAny<TransactionsType>(), token), Times.Never);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Never);
        }

        [TestMethod()]
        public async Task Create_SaveAsyncReturnsZero_ReturnsFalse()
        {
            //arrange
            var transactionsTypeDTO = new TransactionsTypeDTO { TypeId = 1, Name = "Зарплата", IsIncome = true };
            var transactionsType = new TransactionsType { Id = 0, Name = "Зарплата", IsIncome = true };

            _mapper.Setup(m => m.Map<TransactionsType>(transactionsTypeDTO))
                    .Returns(transactionsType);
            _unitOfWork.Setup(uow => uow.TransactionsType.CreateAsync(transactionsType, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(0);

            //act
            var result = await _transactionsTypeService.Create(transactionsTypeDTO, token);

            //assert
            Assert.IsFalse(result);

            _unitOfWork.Verify(uow => uow.TransactionsType.CreateAsync(transactionsType, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [TestMethod()]
        public async Task Create_ValidTransactionsType_ReturnsTrue()
        {
            //arrange
            var transactionsTypeDTO = new TransactionsTypeDTO { TypeId = 1, Name = "Зарплата", IsIncome = true };
            var transactionsType = new TransactionsType { Id = 0, Name = "Зарплата", IsIncome = true };

            _mapper.Setup(m => m.Map<TransactionsType>(transactionsTypeDTO))
                    .Returns(transactionsType);
            _unitOfWork.Setup(uow => uow.TransactionsType.CreateAsync(transactionsType, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(1);

            //act
            var result = await _transactionsTypeService.Create(transactionsTypeDTO, token);

            //assert
            Assert.IsTrue(result);

            _unitOfWork.Verify(uow => uow.TransactionsType.CreateAsync(transactionsType, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [TestMethod()]
        public async Task Delete_TransactionsTypeNotFound_ThrowsKeyNotFoundException()
        {
            //arrange
            int id = 99;

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByIdAsync(id, token))
                        .ReturnsAsync((TransactionsType)null);

            //act

            //assert
            await Assert.ThrowsExceptionAsync<KeyNotFoundException>(() => _transactionsTypeService.Delete(id, token));

            _unitOfWork.Verify(uow => uow.TransactionsType.GetByIdAsync(id, token), Times.Once);
            _unitOfWork.Verify(uow => uow.TransactionsType.DeleteAsync(It.IsAny<TransactionsType>(), token), Times.Never);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Never);
        }

        [TestMethod()]
        public async Task Delete_SaveAsyncReturnsZero_ReturnsFalse()
        {
            //arrange
            int id = 3;
            var transactionsType = new TransactionsType { Id = 3, Name = "Зарплата", IsIncome = true };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByIdAsync(id, token))
                        .ReturnsAsync(transactionsType);
            _unitOfWork.Setup(uow => uow.TransactionsType.DeleteAsync(transactionsType, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(0);

            //act
            var result = await _transactionsTypeService.Delete(id, token);

            //assert
            Assert.IsFalse(result);

            _unitOfWork.Verify(uow => uow.TransactionsType.GetByIdAsync(id, token), Times.Once);
            _unitOfWork.Verify(uow => uow.TransactionsType.DeleteAsync(transactionsType, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [TestMethod()]
        public async Task Delete_Success_ReturnsTrue()
        {
            //arrange
            int id = 3;
            var transactionsType = new TransactionsType { Id = 3, Name = "Зарплата", IsIncome = true };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByIdAsync(id, token))
                        .ReturnsAsync(transactionsType);
            _unitOfWork.Setup(uow => uow.TransactionsType.DeleteAsync(transactionsType, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(1);

            //act
            var result = await _transactionsTypeService.Delete(id, token);

            //assert
            Assert.IsTrue(result);

            _unitOfWork.Verify(uow => uow.TransactionsType.GetByIdAsync(id, token), Times.Once);
            _unitOfWork.Verify(uow => uow.TransactionsType.DeleteAsync(transactionsType, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [TestMethod()]
        public async Task GetAll_ReturnsTransactionsTypeDTOs()
        {
            //arrange
            var transactionsType = new List<TransactionsType>
            {
                new TransactionsType { Id = 1, Name = "Зарплата", IsIncome = true },
                new TransactionsType { Id = 2, Name = "Інвестиції", IsIncome = true },
                new TransactionsType { Id = 3, Name = "Оренда", IsIncome = false },
            };

            var transactionsTypeDTO = new List<TransactionsTypeDTO>
            {
                new TransactionsTypeDTO { TypeId = 1, Name = "Зарплата", IsIncome = true },
                new TransactionsTypeDTO { TypeId = 2, Name = "Інвестиції", IsIncome = true },
                new TransactionsTypeDTO { TypeId = 3, Name = "Оренда", IsIncome = false },
            };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetAllAsync(token))
                        .ReturnsAsync(transactionsType);
            _mapper.Setup(m => m.Map<IEnumerable<TransactionsTypeDTO>>(transactionsType))
                    .Returns(transactionsTypeDTO);

            //act
            var result = await _transactionsTypeService.GetAll(token);

            //assert
            _unitOfWork.Verify(uow => uow.TransactionsType.GetAllAsync(token), Times.Once);

            Assert.AreEqual(transactionsTypeDTO.Count, result.Count());
        }

        [TestMethod()]
        public async Task GetAll_NoTypes_ReturnsEmptyList()
        {
            //arrange
            var transactionsTypes = new List<TransactionsType>();
            var transactionsTypesDTO = new List<TransactionsTypeDTO>();

            _unitOfWork.Setup(uow => uow.TransactionsType.GetAllAsync(token))
                        .ReturnsAsync(transactionsTypes);
            _mapper.Setup(m => m.Map<IEnumerable<TransactionsTypeDTO>>(transactionsTypes))
                    .Returns(transactionsTypesDTO);

            //act
            var result = await _transactionsTypeService.GetAll(token);

            //assert
            _unitOfWork.Verify(uow => uow.TransactionsType.GetAllAsync(token), Times.Once);

            Assert.AreEqual(0, result.Count());
        }

        [TestMethod()]
        public async Task GetAllByIncome_ReturnsIncomeTypes()
        {
            //arrange
            bool isIncome = true;

            var transactionsType = new List<TransactionsType>
            {
                new TransactionsType { Id = 1, Name = "Зарплата", IsIncome = true },
                new TransactionsType { Id = 2, Name = "Інвестиції", IsIncome = true },
                new TransactionsType { Id = 3, Name = "Оренда", IsIncome = false },
            };

            var transactionsTypeDTO = new List<TransactionsTypeDTO>
            {
                new TransactionsTypeDTO { TypeId = 1, Name = "Зарплата", IsIncome = true },
                new TransactionsTypeDTO { TypeId = 2, Name = "Інвестиції", IsIncome = true },
                new TransactionsTypeDTO { TypeId = 3, Name = "Оренда", IsIncome = false },
            };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetAllAsync(token))
                        .ReturnsAsync(transactionsType);
            _mapper.Setup(m => m.Map<IEnumerable<TransactionsTypeDTO>>(transactionsType))
                    .Returns(transactionsTypeDTO);

            //act
            var result = await _transactionsTypeService.GetAllByIncome(isIncome, token);

            //assert
            _unitOfWork.Verify(uow => uow.TransactionsType.GetAllAsync(token), Times.Once);

            Assert.AreEqual(2, result.Count());
            Assert.IsTrue(result.All(x => x.IsIncome));
        }

        [TestMethod()]
        public async Task GetAllByIncome_ReturnsExpenseTypes()
        {
            //arrange
            bool isIncome = false;

            var transactionsType = new List<TransactionsType>
            {
                new TransactionsType { Id = 1, Name = "Зарплата", IsIncome = true },
                new TransactionsType { Id = 2, Name = "Покупки", IsIncome = false },
                new TransactionsType { Id = 3, Name = "Оренда", IsIncome = false },
            };

            var transactionsTypeDTO = new List<TransactionsTypeDTO>
            {
                new TransactionsTypeDTO { TypeId = 1, Name = "Зарплата", IsIncome = true },
                new TransactionsTypeDTO { TypeId = 2, Name = "Покупки", IsIncome = false },
                new TransactionsTypeDTO { TypeId = 3, Name = "Оренда", IsIncome = false },
            };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetAllAsync(token))
                        .ReturnsAsync(transactionsType);
            _mapper.Setup(m => m.Map<IEnumerable<TransactionsTypeDTO>>(transactionsType))
                    .Returns(transactionsTypeDTO);

            //act
            var result = await _transactionsTypeService.GetAllByIncome(isIncome, token);

            //assert
            _unitOfWork.Verify(uow => uow.TransactionsType.GetAllAsync(token), Times.Once);

            Assert.AreEqual(2, result.Count());
            Assert.IsTrue(result.All(x => !x.IsIncome));
        }

        [TestMethod()]
        public async Task GetAllByIncome_NoTypes_ReturnsEmptyList()
        {
            //arrange
            bool isIncome = true;

            var transactionsType = new List<TransactionsType>
            {
                new TransactionsType { Id = 2, Name = "Покупки", IsIncome = false },
                new TransactionsType { Id = 3, Name = "Оренда", IsIncome = false },
            };

            var transactionsTypeDTO = new List<TransactionsTypeDTO>
            {
                new TransactionsTypeDTO { TypeId = 2, Name = "Покупки", IsIncome = false },
                new TransactionsTypeDTO { TypeId = 3, Name = "Оренда", IsIncome = false },
            };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetAllAsync(token))
                        .ReturnsAsync(transactionsType);
            _mapper.Setup(m => m.Map<IEnumerable<TransactionsTypeDTO>>(transactionsType))
                    .Returns(transactionsTypeDTO);

            //act
            var result = await _transactionsTypeService.GetAllByIncome(isIncome, token);

            //assert
            _unitOfWork.Verify(uow => uow.TransactionsType.GetAllAsync(token), Times.Once);

            Assert.AreEqual(0, result.Count());
        }

        [TestMethod()]
        public async Task GetById_TransactionsTypeNotFound_ThrowsKeyNotFoundException()
        {
            //arrange
            int id = 99;

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByIdAsync(id, token))
                        .ReturnsAsync((TransactionsType)null);

            //act

            //assert
            await Assert.ThrowsExceptionAsync<KeyNotFoundException>(() => _transactionsTypeService.GetById(id, token));

            _unitOfWork.Verify(uow => uow.TransactionsType.GetByIdAsync(id, token), Times.Once);
        }

        [TestMethod()]
        public async Task GetById_Success_ReturnsTransactionsType()
        {
            //arrange
            int id = 3;
            var transactionsType = new TransactionsType { Id = 3, Name = "Зарплата", IsIncome = true };
            var transactionsTypeDTO = new TransactionsTypeDTO { TypeId = 3, Name = "Зарплата", IsIncome = true };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByIdAsync(id, token))
                        .ReturnsAsync(transactionsType);
            _mapper.Setup(m => m.Map<TransactionsTypeDTO>(transactionsType))
                    .Returns(transactionsTypeDTO);

            //act
            var result = await _transactionsTypeService.GetById(id, token);

            //assert
            _unitOfWork.Verify(uow => uow.TransactionsType.GetByIdAsync(id, token), Times.Once);

            Assert.IsNotNull(result);
            Assert.AreEqual(transactionsType.Name, result.Name);
            Assert.AreEqual(transactionsType.Id, result.TypeId);
            Assert.AreEqual(transactionsType.IsIncome, result.IsIncome);
        }

        [TestMethod()]
        public async Task GetByName_TransactionsTypeNotFound_ThrowsKeyNotFoundException()
        {
            //arrange
            string name = "Податки";

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByNameAsync(name, token))
                        .ReturnsAsync((TransactionsType)null);

            //act

            //assert
            await Assert.ThrowsExceptionAsync<KeyNotFoundException>(() => _transactionsTypeService.GetByName(name, token));

            _unitOfWork.Verify(uow => uow.TransactionsType.GetByNameAsync(name, token), Times.Once);
        }

        [TestMethod()]
        public async Task GetByName_Success_ReturnsTransactionsType()
        {
            //arrange
            string name = "Податки";
            var transactionsType = new TransactionsType { Id = 3, Name = "Податки", IsIncome = true };
            var transactionsTypeDTO = new TransactionsTypeDTO { TypeId = 3, Name = "Податки", IsIncome = true };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByNameAsync(name, token))
                        .ReturnsAsync(transactionsType);
            _mapper.Setup(m => m.Map<TransactionsTypeDTO>(transactionsType))
                    .Returns(transactionsTypeDTO);

            //act
            var result = await _transactionsTypeService.GetByName(name, token);

            //assert
            _unitOfWork.Verify(uow => uow.TransactionsType.GetByNameAsync(name, token), Times.Once);

            Assert.IsNotNull(result);
            Assert.AreEqual(transactionsType.Name, result.Name);
            Assert.AreEqual(transactionsType.Id, result.TypeId);
            Assert.AreEqual(transactionsType.IsIncome, result.IsIncome);
        }

        [TestMethod()]
        public async Task TransactionsTypeExist_TransactionsTypeNotFound_ReturnsFalse()
        {
            //arrange
            int id = 99;

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByIdAsync(id, token))
                        .ReturnsAsync((TransactionsType)null);

            //act
            var result = await _transactionsTypeService.TransactionsTypeExist(id, token);

            //assert
            _unitOfWork.Verify(uow => uow.TransactionsType.GetByIdAsync(id, token), Times.Once);

            Assert.IsFalse(result);
        }

        [TestMethod()]
        public async Task TransactionsTypeExist_TransactionsTypeExists_ReturnsTrue()
        {
            //arrange
            int id = 3;
            var transactionsType = new TransactionsType { Id = 3, Name = "Зарплата", IsIncome = true };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByIdAsync(id, token))
                        .ReturnsAsync(transactionsType);

            //act
            var result = await _transactionsTypeService.TransactionsTypeExist(id, token);

            //assert
            _unitOfWork.Verify(uow => uow.TransactionsType.GetByIdAsync(id, token), Times.Once);

            Assert.IsTrue(result);
        }

        [TestMethod()]
        public async Task TransactionsTypeNameCheck_TransactionsTypeNameNotExists_ReturnsFalse()
        {
            //arrange
            string name = "Інвестиції";

            var transactionsType = new List<TransactionsType>
            {
                new TransactionsType { Id = 1, Name = "Зарплата", IsIncome = true },
                new TransactionsType { Id = 2, Name = "Покупки", IsIncome = false },
                new TransactionsType { Id = 3, Name = "Оренда", IsIncome = false },
            };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetAllAsync(token))
                        .ReturnsAsync(transactionsType);

            //act
            var result = await _transactionsTypeService.TransactionsTypeNameCheck(name, token);

            //assert
            _unitOfWork.Verify(uow => uow.TransactionsType.GetAllAsync(token), Times.Once);

            Assert.IsFalse(result);
        }

        [TestMethod()]
        public async Task TransactionsTypeNameCheck_TransactionsTypeNameExists_ReturnsTrue()
        {
            //arrange
            string name = "Зарплата";

            var transactionsType = new List<TransactionsType>
            {
                new TransactionsType { Id = 1, Name = "Зарплата", IsIncome = true },
                new TransactionsType { Id = 2, Name = "Покупки", IsIncome = false },
                new TransactionsType { Id = 3, Name = "Оренда", IsIncome = false },
            };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetAllAsync(token))
                        .ReturnsAsync(transactionsType);

            //act
            var result = await _transactionsTypeService.TransactionsTypeNameCheck(name, token);

            //assert
            _unitOfWork.Verify(uow => uow.TransactionsType.GetAllAsync(token), Times.Once);

            Assert.IsTrue(result);
        }

        [TestMethod()]
        public async Task Update_TransactionsTypeNotFound_ThrowsKeyNotFoundException()
        {
            //arrange
            var transactionsTypeDTO = new TransactionsTypeDTO { TypeId = 3, Name = "Зарплата", IsIncome = true };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByIdAsync(transactionsTypeDTO.TypeId, token))
                        .ReturnsAsync((TransactionsType)null);

            //act

            //assert
            await Assert.ThrowsExceptionAsync<KeyNotFoundException>(() => _transactionsTypeService.Update(transactionsTypeDTO, token));

            _unitOfWork.Verify(uow => uow.TransactionsType.GetByIdAsync(transactionsTypeDTO.TypeId, token), Times.Once);
            _unitOfWork.Verify(uow => uow.TransactionsType.Update(It.IsAny<TransactionsType>(), token), Times.Never);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Never);
        }

        [TestMethod()]
        public async Task Update_SaveAsyncReturnsZero_ReturnsFalse()
        {
            //arrange
            var transactionsType = new TransactionsType { Id = 3, Name = "Зарплата", IsIncome = true };
            var transactionsTypeDTO = new TransactionsTypeDTO { TypeId = 3, Name = "Зарплата", IsIncome = true };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByIdAsync(transactionsTypeDTO.TypeId, token))
                        .ReturnsAsync(transactionsType);
            _mapper.Setup(m => m.Map<TransactionsType>(transactionsTypeDTO))
                        .Returns(transactionsType);
            _unitOfWork.Setup(uow => uow.TransactionsType.DeleteAsync(transactionsType, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(0);

            //act
            var result = await _transactionsTypeService.Update(transactionsTypeDTO, token);

            //assert
            Assert.IsFalse(result);

            _unitOfWork.Verify(uow => uow.TransactionsType.GetByIdAsync(transactionsTypeDTO.TypeId, token), Times.Once);
            _unitOfWork.Verify(uow => uow.TransactionsType.Update(transactionsType, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [TestMethod()]
        public async Task Update_Success_ReturnsTrue()
        {
            //arrange
            var transactionsType = new TransactionsType { Id = 3, Name = "Зарплата", IsIncome = true };
            var transactionsTypeDTO = new TransactionsTypeDTO { TypeId = 3, Name = "Зарплата", IsIncome = true };

            _unitOfWork.Setup(uow => uow.TransactionsType.GetByIdAsync(transactionsTypeDTO.TypeId, token))
                        .ReturnsAsync(transactionsType);
            _mapper.Setup(m => m.Map<TransactionsType>(transactionsTypeDTO))
                        .Returns(transactionsType);
            _unitOfWork.Setup(uow => uow.TransactionsType.DeleteAsync(transactionsType, token))
                        .Returns(Task.CompletedTask);
            _unitOfWork.Setup(uow => uow.SaveAsync()).ReturnsAsync(1);

            //act
            var result = await _transactionsTypeService.Update(transactionsTypeDTO, token);

            //assert
            Assert.IsTrue(result);

            _unitOfWork.Verify(uow => uow.TransactionsType.GetByIdAsync(transactionsTypeDTO.TypeId, token), Times.Once);
            _unitOfWork.Verify(uow => uow.TransactionsType.Update(transactionsType, token), Times.Once);
            _unitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }
    }
}