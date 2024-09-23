using Microsoft.AspNetCore.Mvc;
using Task_11.BLL.Models.DTO;
using Moq;
using Task_11.BLL.Interfaces.IServices;

namespace Task_11.Controllers.Tests
{
    [TestClass()]
    public class TransactionsTypeControllerTests
    {
        private CancellationToken token = new CancellationToken();
        private Mock<ITransactionsTypeService> _transactionsTypeService;
        private TransactionsTypeController _transactionsTypeController;

        [TestInitialize]
        public void Setup()
        {
            _transactionsTypeService = new Mock<ITransactionsTypeService>();
            _transactionsTypeController = new TransactionsTypeController(_transactionsTypeService.Object);
        }

        [TestMethod()]
        public async Task GetAllTransactionsTypes_Get_ValidModel_ReturnsOkWithTransactionsTypes()
        {
            //arrange
            var transactionsTypes = new List<TransactionsTypeDTO>
            {
                new TransactionsTypeDTO{TypeId = 1, Name = "Зарплата", IsIncome = true },
                new TransactionsTypeDTO{TypeId = 2, Name = "Оренда", IsIncome = false }
            };

            _transactionsTypeService.Setup(x => x.GetAll(token))
                                    .ReturnsAsync(transactionsTypes);

            //act
            var result = await _transactionsTypeController.GetAllTransactionsTypes(token);

            //assert
            _transactionsTypeService.Verify(service => service.GetAll(token), Times.Once);

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);

            var models = okResult.Value as List<TransactionsTypeDTO>;
            Assert.IsNotNull(models);
            Assert.AreEqual(2, models.Count());
            Assert.AreEqual("Зарплата", models[0].Name);
            Assert.AreEqual(false, models[1].IsIncome);
        }

        [TestMethod()]
        public async Task GetAllTransactionsTypes_Get_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            _transactionsTypeController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _transactionsTypeController.GetAllTransactionsTypes(token);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);

            var serializableError = badRequestResult.Value as SerializableError;
            Assert.IsNotNull(serializableError);
            Assert.IsTrue(serializableError.ContainsKey("Test"));
            Assert.AreEqual(1, serializableError.Count);
        }

        [TestMethod()]
        public async Task GetTransactionTypeByIncome_Get_ValidModel_ReturnsOkWithTransactionsTypes()
        {
            //arrange
            var transactionsTypes = new List<TransactionsTypeDTO>
            {
                new TransactionsTypeDTO{TypeId = 1, Name = "Зарплата", IsIncome = true },
                new TransactionsTypeDTO{TypeId = 2, Name = "Премія", IsIncome = true }
            };
            var isIncome = true;
            _transactionsTypeService.Setup(x => x.GetAllByIncome(isIncome, token))
                                    .ReturnsAsync(transactionsTypes);

            //act
            var result = await _transactionsTypeController.GetTransactionTypeByIncome(token, isIncome);

            //assert
            _transactionsTypeService.Verify(service => service.GetAllByIncome(isIncome, token), Times.Once);

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);

            var models = okResult.Value as List<TransactionsTypeDTO>;
            Assert.IsNotNull(models);
            Assert.AreEqual(2, models.Count);
            Assert.AreEqual("Зарплата", models[0].Name);
            Assert.AreEqual(isIncome, models[1].IsIncome);
        }

        [TestMethod()]
        public async Task GetTransactionTypeByIncome_Get_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            _transactionsTypeController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _transactionsTypeController.GetTransactionTypeByIncome(token, true);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);

            var serializableError = badRequestResult.Value as SerializableError;
            Assert.IsNotNull(serializableError);
            Assert.IsTrue(serializableError.ContainsKey("Test"));
            Assert.AreEqual(1, serializableError.Count);
            //Assert.AreEqual("Invalid Model", _transactionsTypeController.ModelState.Root.Children[0].Errors[0].ErrorMessage);
        }

        [TestMethod()]
        public async Task GetTransactionTypeById_Get_ValidModel_ReturnsOkWithTransactionsType()
        {
            //arrange
            var id = 1;

            var transactionsTypes = new TransactionsTypeDTO { TypeId = id, Name = "Зарплата", IsIncome = true };

            _transactionsTypeService.Setup(x => x.GetById(id, token))
                                    .ReturnsAsync(transactionsTypes);

            //act
            var result = await _transactionsTypeController.GetTransactionTypeById(token, id);

            //assert
            _transactionsTypeService.Verify(service => service.GetById(id, token), Times.Once);

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);

            var model = okResult.Value as TransactionsTypeDTO;
            Assert.IsNotNull(model);
            Assert.AreEqual(id, model.TypeId);
            Assert.AreEqual("Зарплата", model.Name);
            Assert.AreEqual(true, model.IsIncome);
        }

        [TestMethod()]
        public async Task GetTransactionTypeById_Get_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            var id = 1;
            _transactionsTypeController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _transactionsTypeController.GetTransactionTypeById(token, id);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);

            var serializableError = badRequestResult.Value as SerializableError;
            Assert.IsNotNull(serializableError);
            Assert.IsTrue(serializableError.ContainsKey("Test"));
            Assert.AreEqual(1, serializableError.Count);
            Assert.AreEqual("Invalid Model", _transactionsTypeController.ModelState.Root.Children[0].Errors[0].ErrorMessage);
        }

        [TestMethod()]
        public async Task GetTransactionTypeById_Get_InvalidId_ReturnsNotFound()
        {
            //arrange
            var id = 999;

            _transactionsTypeService.Setup(x => x.GetById(id, token))
                                    .ReturnsAsync((TransactionsTypeDTO)null);

            //act
            var result = await _transactionsTypeController.GetTransactionTypeById(token, id);

            //assert
            _transactionsTypeService.Verify(service => service.GetById(id, token), Times.Once);

            var notFoundResult = result as NotFoundResult;
            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);
        }

        [TestMethod()]
        public async Task CreateTransactionsType_Post_TransactionsTypeIsNull_ReturnsBadRequest()
        {
            //arrange
            TransactionsTypeDTO sendModel = null;

            //act
            var result = await _transactionsTypeController.CreateTransactionsType(sendModel, token);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual("TransactionsTypeDTO is null", badRequestResult.Value);
        }

        [TestMethod()]
        public async Task CreateTransactionsType_Post_NameExists_ReturnsConflict()
        {
            //arrange
            var sendModel = new TransactionsTypeDTO { Name = "Зарплата", IsIncome = true };

            _transactionsTypeService.Setup(service => service.TransactionsTypeNameCheck(sendModel.Name, token))
                                    .ReturnsAsync(true);   

            //act
            var result = await _transactionsTypeController.CreateTransactionsType(sendModel, token);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeNameCheck(sendModel.Name, token), Times.Once);

            var objectResult = result as ObjectResult;
            Assert.IsNotNull(objectResult);
            Assert.AreEqual(409, objectResult.StatusCode);
            Assert.AreEqual(1, _transactionsTypeController.ModelState.Count);
            Assert.IsTrue(_transactionsTypeController.ModelState.ContainsKey(""));
        }

        [TestMethod()]
        public async Task CreateTransactionsType_Post_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            var sendModel = new TransactionsTypeDTO();
            _transactionsTypeController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _transactionsTypeController.CreateTransactionsType(sendModel, token);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual(1, _transactionsTypeController.ModelState.Count);
            Assert.IsTrue(_transactionsTypeController.ModelState.ContainsKey("Test"));
            Assert.AreEqual("Invalid Model", _transactionsTypeController.ModelState.Root.Children[0].Errors[0].ErrorMessage);
        }

        [TestMethod()]
        public async Task CreateTransactionsType_Post_FiledToCreate_ReturnsServerError()
        {
            //arrange
            var sendModel = new TransactionsTypeDTO { Name = "Зарплата", IsIncome = true };

            _transactionsTypeService.Setup(service => service.TransactionsTypeNameCheck(sendModel.Name, token))
                                    .ReturnsAsync(false);
            _transactionsTypeService.Setup(service => service.Create(sendModel, token))
                                    .ReturnsAsync(false);

            //act
            var result = await _transactionsTypeController.CreateTransactionsType(sendModel, token);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeNameCheck(sendModel.Name, token), Times.Once);
            _transactionsTypeService.Verify(service => service.Create(sendModel, token), Times.Once);

            var objectResult = result as ObjectResult;
            Assert.IsNotNull(objectResult);
            Assert.AreEqual(500, objectResult.StatusCode);
            Assert.AreEqual(1, _transactionsTypeController.ModelState.Count);
            Assert.IsTrue(_transactionsTypeController.ModelState.ContainsKey(""));
            Assert.AreEqual("Something went wrong while saving", _transactionsTypeController.ModelState.Root.Errors[0].ErrorMessage);
        }

        [TestMethod()]
        public async Task CreateTransactionsType_Post_Success_ReturnsOk()
        {
            //arrange
            var sendModel = new TransactionsTypeDTO { Name = "Зарплата", IsIncome = true };

            _transactionsTypeService.Setup(service => service.TransactionsTypeNameCheck(sendModel.Name, token))
                                    .ReturnsAsync(false);
            _transactionsTypeService.Setup(service => service.Create(sendModel, token))
                                    .ReturnsAsync(true);

            //act
            var result = await _transactionsTypeController.CreateTransactionsType(sendModel, token);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeNameCheck(sendModel.Name, token), Times.Once);
            _transactionsTypeService.Verify(service => service.Create(sendModel, token), Times.Once);

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual("Successfully created", okResult.Value);
        }

        [TestMethod()]
        public async Task UpdateTransactionsType_Put_TransactionsTypeIsNull_ReturnsBadRequest()
        {
            //arrange
            TransactionsTypeDTO sendModel = null;
            int typeId = 1;

            //act
            var result = await _transactionsTypeController.UpdateTransactionsType(typeId, sendModel, token);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual("TransactionsTypeDTO is null", badRequestResult.Value);
        }

        [TestMethod()]
        public async Task UpdateTransactionsType_Put_TypeIdDifferent_ReturnsBadRequest()
        {
            //arrange
            TransactionsTypeDTO sendModel = new TransactionsTypeDTO { TypeId = 2 };
            int typeId = 1;

            //act
            var result = await _transactionsTypeController.UpdateTransactionsType(typeId, sendModel, token);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual("Id and model id do not match", badRequestResult.Value);
        }

        [TestMethod()]
        public async Task UpdateTransactionsType_Put_TransactionsTypeNotFound_ReturnsBadRequest()
        {
            //arrange
            TransactionsTypeDTO sendModel = new TransactionsTypeDTO { TypeId = 1, Name = "Оренда", IsIncome = false };
            int typeId = 1;

            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(typeId, token))
                                    .ReturnsAsync(false);

            //act
            var result = await _transactionsTypeController.UpdateTransactionsType(typeId, sendModel, token);

            //assert
            var notFoundResult = result as NotFoundResult;
            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);
        }

        [TestMethod()]
        public async Task UpdateTransactionsType_Put_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            var sendModel = new TransactionsTypeDTO();
            int typeId = 1;
            _transactionsTypeController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _transactionsTypeController.UpdateTransactionsType(typeId, sendModel, token);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual(1, _transactionsTypeController.ModelState.Count);
            Assert.IsTrue(_transactionsTypeController.ModelState.ContainsKey("Test"));
            Assert.AreEqual("Invalid Model", _transactionsTypeController.ModelState.Root.Children[0].Errors[0].ErrorMessage);
        }

        [TestMethod()]
        public async Task UpdateTransactionsType_Put_FiledToUpdated_ReturnsServerError()
        {
            //arrange
            TransactionsTypeDTO sendModel = new TransactionsTypeDTO { TypeId = 1, Name = "Оренда", IsIncome = false };
            int typeId = 1;

            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(typeId, token))
                                    .ReturnsAsync(true);
            _transactionsTypeService.Setup(service => service.Update(sendModel, token))
                                    .ReturnsAsync(false);

            //act
            var result = await _transactionsTypeController.UpdateTransactionsType(typeId, sendModel, token);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeExist(typeId, token), Times.Once);
            _transactionsTypeService.Verify(service => service.Update(sendModel, token), Times.Once);

            var objectResult = result as ObjectResult;
            Assert.IsNotNull(objectResult);
            Assert.AreEqual(500, objectResult.StatusCode);
            Assert.AreEqual(1, _transactionsTypeController.ModelState.Count);
            Assert.IsTrue(_transactionsTypeController.ModelState.ContainsKey(""));
            Assert.AreEqual("Something went wrong while updating Transactions Type", _transactionsTypeController.ModelState.Root.Errors[0].ErrorMessage);
        }

        [TestMethod()]
        public async Task UpdateTransactionsType_Put_Success_ReturnsOk()
        {
            //arrange
            TransactionsTypeDTO sendModel = new TransactionsTypeDTO { TypeId = 1, Name = "Оренда", IsIncome = false };
            int typeId = 1;

            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(typeId, token))
                                    .ReturnsAsync(true);
            _transactionsTypeService.Setup(service => service.Update(sendModel, token))
                                    .ReturnsAsync(true);

            //act
            var result = await _transactionsTypeController.UpdateTransactionsType(typeId, sendModel, token);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeExist(typeId, token), Times.Once);
            _transactionsTypeService.Verify(service => service.Update(sendModel, token), Times.Once);

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual("Transactions Type updated successfully", okResult.Value);
        }

        [TestMethod()]
        public async Task DeleteTransactionsType_Delete_TransactionsTypeNotFound_ReturnsBadRequest()
        {
            //arrange
            int typeId = 1;

            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(typeId, token))
                                    .ReturnsAsync(false);

            //act
            var result = await _transactionsTypeController.DeleteTransactionsType(token, typeId);

            //assert
            var notFoundResult = result as NotFoundResult;
            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);
        }

        [TestMethod()]
        public async Task DeleteTransactionsType_Delete_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            int typeId = 1;
            _transactionsTypeController.ModelState.AddModelError("Test", "Invalid Model");
            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(typeId, token))
                        .ReturnsAsync(true);

            //act
            var result = await _transactionsTypeController.DeleteTransactionsType(token, typeId);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeExist(typeId, token), Times.Once);

            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual(1, _transactionsTypeController.ModelState.Count);
            Assert.IsTrue(_transactionsTypeController.ModelState.ContainsKey("Test"));
            Assert.AreEqual("Invalid Model", _transactionsTypeController.ModelState.Root.Children[0].Errors[0].ErrorMessage);
        }

        [TestMethod()]
        public async Task DeleteTransactionsType_Delete_FiledToDeleted_ReturnsServerError()
        {
            //arrange
            int typeId = 1;

            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(typeId, token))
                                    .ReturnsAsync(true);
            _transactionsTypeService.Setup(service => service.Delete(typeId, token))
                                    .ReturnsAsync(false);

            //act
            var result = await _transactionsTypeController.DeleteTransactionsType(token, typeId);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeExist(typeId, token), Times.Once);
            _transactionsTypeService.Verify(service => service.Delete(typeId, token), Times.Once);

            var objectResult = result as ObjectResult;
            Assert.IsNotNull(objectResult);
            Assert.AreEqual(500, objectResult.StatusCode);
            Assert.AreEqual(1, _transactionsTypeController.ModelState.Count);
            Assert.IsTrue(_transactionsTypeController.ModelState.ContainsKey(""));
            Assert.AreEqual("Something went wrong while deleting Transactions Type", _transactionsTypeController.ModelState.Root.Errors[0].ErrorMessage);
        }

        [TestMethod()]
        public async Task DeleteTransactionsType_Delete_Success_ReturnsOk()
        {
            //arrange
            int typeId = 1;

            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(typeId, token))
                                    .ReturnsAsync(true);
            _transactionsTypeService.Setup(service => service.Delete(typeId, token))
                                    .ReturnsAsync(true);

            //act
            var result = await _transactionsTypeController.DeleteTransactionsType(token, typeId);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeExist(typeId, token), Times.Once);
            _transactionsTypeService.Verify(service => service.Delete(typeId, token), Times.Once);

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual("Transactions Type deleted successfully", okResult.Value);
        }
    }
}