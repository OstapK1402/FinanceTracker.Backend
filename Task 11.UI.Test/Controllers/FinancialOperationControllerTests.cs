using Moq;
using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Task_11.Controllers.Tests
{
    [TestClass()]
    public class FinancialOperationControllerTests
    {
        private CancellationToken token;
        private Mock<IFinancialOperationService> _financialOperationService;
        private Mock<ITransactionsTypeService> _transactionsTypeService;
        private FinancialOperationController _financialOperationController;

        [TestInitialize]
        public void Setup()
        {
            token = CancellationToken.None;
            _financialOperationService = new Mock<IFinancialOperationService>();
            _transactionsTypeService = new Mock<ITransactionsTypeService>();
            _financialOperationController = new FinancialOperationController(_financialOperationService.Object, _transactionsTypeService.Object);
        }

        [TestMethod()]
        public async Task GetAllFinancialOperationsTest_Get_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            _financialOperationService.Setup(service => service.GetAll(token))
                                        .ReturnsAsync(new List<FinancialOperationDTO>());
            _financialOperationController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _financialOperationController.GetAllFinancialOperations(token);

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
        public async Task GetAllFinancialOperationsTest_Get_ValidModel_ReturnsOkWithFinancialOperations()
        {
            //arrange
            var financialOperations = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO {Amount = 300, OperationDate =  DateTime.Now, TransactionsTypeId = 3, Description = "Test" },
                new FinancialOperationDTO {Amount = 450, OperationDate =  DateTime.Now, TransactionsTypeId = 2, Description = "Test" }
            };

            _financialOperationService.Setup(service => service.GetAll(token))
                                        .ReturnsAsync(financialOperations);

            //act
            var result = await _financialOperationController.GetAllFinancialOperations(token);

            //assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);

            var models = okResult.Value as List<FinancialOperationDTO>;
            Assert.IsNotNull(models);
            Assert.AreEqual(2, models.Count);
            Assert.AreEqual(financialOperations[0].Amount, models[0].Amount);
            Assert.AreEqual(financialOperations[1].TransactionsTypeId, models[1].TransactionsTypeId);
        }

        [TestMethod()]
        public async Task GetAllFinancialOperationsByDate_Get_InvalidDate_ReturnsBadRequest()
        {
            //arrange
            var date = DateTime.MinValue;

            //act
            var result = await _financialOperationController.GetAllFinancialOperationsByDate(token, date);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual("The date is incorrect", badRequestResult.Value);
        }

        [TestMethod()]
        public async Task GetAllFinancialOperationsByDate_Get_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            var date = DateTime.Now;
            _financialOperationService.Setup(service => service.GetAllByDate(date, token))
                                        .ReturnsAsync(new List<FinancialOperationDTO>());
            _financialOperationController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _financialOperationController.GetAllFinancialOperationsByDate(token, date);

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
        public async Task GetAllFinancialOperationsByDate_Get_ValidModel_ReturnsOkWithFinancialOperations()
        {
            //arrange
            var date = DateTime.Today;

            var financialOperations = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO {Amount = 300, OperationDate = date, TransactionsTypeId = 3, Description = "Test" },
                new FinancialOperationDTO {Amount = 450, OperationDate = date, TransactionsTypeId = 2, Description = "Test" }
            };

            _financialOperationService.Setup(service => service.GetAllByDate(date, token))
                                        .ReturnsAsync(financialOperations);

            //act
            var result = await _financialOperationController.GetAllFinancialOperationsByDate(token, date);

            //assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);

            var models = okResult.Value as List<FinancialOperationDTO>;
            Assert.IsNotNull(models);
            Assert.AreEqual(2, models.Count);
            Assert.AreEqual(financialOperations[0].Amount, models[0].Amount);
            Assert.AreEqual(date, models[1].OperationDate);
        }

        [TestMethod()]
        public async Task GetFinancialOperationById_Get_InvalidId_ReturnsNotFound()
        {
            //arrange
            int id = 996;
            _financialOperationService.Setup(service => service.GetById(id, token))
                                        .ReturnsAsync((FinancialOperationDTO)null);

            //act
            var result = await _financialOperationController.GetFinancialOperationById(token, id);

            //assert
            var notFoundResult = result as NotFoundResult;
            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);
        }

        [TestMethod()]
        public async Task GetFinancialOperationById_Get_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            int id = 4;
            var financialOperation = new FinancialOperationDTO 
            {OperationId = id, Amount = 300 ,OperationDate = DateTime.Now, TransactionsTypeId = 5 };

            _financialOperationService.Setup(service => service.GetById(id, token))
                                        .ReturnsAsync(financialOperation);

            _financialOperationController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _financialOperationController.GetFinancialOperationById(token, id);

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
        public async Task GetFinancialOperationById_Get_ValidModel_ReturnsOkWithFinancialOperation()
        {
            //arrange
            int id = 4;
            var financialOperation = new FinancialOperationDTO
            { OperationId = id, Amount = 300, OperationDate = DateTime.Now, TransactionsTypeId = 5 };

            _financialOperationService.Setup(service => service.GetById(id, token))
                                        .ReturnsAsync(financialOperation);

            //act
            var result = await _financialOperationController.GetFinancialOperationById(token, id);

            //assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);

            var model = okResult.Value as FinancialOperationDTO;
            Assert.IsNotNull(model);
            Assert.AreEqual(financialOperation.Amount, model.Amount);
            Assert.AreEqual(financialOperation.TransactionsTypeId, model.TransactionsTypeId);
        }

        [TestMethod()]
        public async Task CreateFinancialOperation_Post_FinancialOperationIsNull_ReturnsBadRequest()
        {
            //arrange
            FinancialOperationDTO sendModel = null;

            //act
            var result = await _financialOperationController.CreateFinancialOperation(sendModel, token);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual("FinancialOperationDTO is null", badRequestResult.Value);
        }

        [TestMethod()]
        public async Task CreateFinancialOperation_Post_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            var sendModel = new FinancialOperationDTO { Amount = 400, TransactionsTypeId = 5, OperationDate = DateTime.Today };

            _financialOperationController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _financialOperationController.CreateFinancialOperation(sendModel, token);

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
        public async Task CreateFinancialOperation_Post_TransactionsTypeNotExists_ReturnsBadRequest()
        {
            //arrange
            var sendModel = new FinancialOperationDTO { Amount = 400, TransactionsTypeId = 56, OperationDate = DateTime.Today };
            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(sendModel.TransactionsTypeId, token))
                                    .ReturnsAsync(false);

            //act
            var result = await _financialOperationController.CreateFinancialOperation(sendModel, token);

            //assert
            var objectResult = result as ObjectResult;
            Assert.IsNotNull(objectResult);
            Assert.AreEqual(422, objectResult.StatusCode);
            Assert.AreEqual(1, _financialOperationController.ModelState.Count);
            Assert.IsTrue(_financialOperationController.ModelState.ContainsKey(""));
        }

        [TestMethod()]
        public async Task CreateTransactionsType_Post_FiledToCreate_ReturnsServerError()
        {
            //arrange
            var sendModel = new FinancialOperationDTO { Amount = 400, TransactionsTypeId = 56, OperationDate = DateTime.Today };

            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(sendModel.TransactionsTypeId, token))
                                    .ReturnsAsync(true);
            _financialOperationService.Setup(service => service.Create(sendModel, token))
                                    .ReturnsAsync(false);

            //act
            var result = await _financialOperationController.CreateFinancialOperation(sendModel, token);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeExist(sendModel.TransactionsTypeId, token), Times.Once);
            _financialOperationService.Verify(service => service.Create(sendModel, token), Times.Once);

            var objectResult = result as ObjectResult;
            Assert.IsNotNull(objectResult);
            Assert.AreEqual(500, objectResult.StatusCode);
            Assert.AreEqual(1, _financialOperationController.ModelState.Count);
            Assert.IsTrue(_financialOperationController.ModelState.ContainsKey(""));
            Assert.AreEqual("Something went wrong while saving", _financialOperationController.ModelState.Root.Errors[0].ErrorMessage);
        }
        [TestMethod()]
        public async Task CreateTransactionsType_Post_Success_ReturnsOk()
        {
            //arrange
            var sendModel = new FinancialOperationDTO { Amount = 400, TransactionsTypeId = 56, OperationDate = DateTime.Today };

            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(sendModel.TransactionsTypeId, token))
                                    .ReturnsAsync(true);
            _financialOperationService.Setup(service => service.Create(sendModel, token))
                                    .ReturnsAsync(true);

            //act
            var result = await _financialOperationController.CreateFinancialOperation(sendModel, token);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeExist(sendModel.TransactionsTypeId, token), Times.Once);
            _financialOperationService.Verify(service => service.Create(sendModel, token), Times.Once);

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual("Successfully created", okResult.Value);
        }

        [TestMethod()]
        public async Task UpdateFinancialOperation_Put_FinancialOperationIsNull_ReturnsBadRequest()
        {
            //arrange
            int id = 1;
            FinancialOperationDTO sendModel = null;

            //act
            var result = await _financialOperationController.UpdateFinancialOperation(id, sendModel, token);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual("FinancialOperationDTO is null", badRequestResult.Value);
        }
        [TestMethod()]
        public async Task UpdateFinancialOperation_Put_OperationIdDifferent_ReturnsBadRequest()
        {
            //arrange
            int id = 1;
            var sendModel = new FinancialOperationDTO { OperationId = 2, Amount = 400, TransactionsTypeId = 56, OperationDate = DateTime.Today };

            //act
            var result = await _financialOperationController.UpdateFinancialOperation(id, sendModel, token);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual("Id and model Id do not match", badRequestResult.Value);
        }

        [TestMethod()]
        public async Task UpdateFinancialOperation_Put_FinancialOperationNotExist_ReturnsNotFound()
        {
            //arrange
            int id = 1;
            var sendModel = new FinancialOperationDTO { OperationId = id, Amount = 400, TransactionsTypeId = 56, OperationDate = DateTime.Today };

            _financialOperationService.Setup(service => service.FinancialOperationExist(id, token))
                                        .ReturnsAsync(false);

            //act
            var result = await _financialOperationController.UpdateFinancialOperation(id, sendModel, token);

            //assert
            var notFoundResult = result as NotFoundResult;
            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);
        }

        [TestMethod()]
        public async Task UpdateFinancialOperation_Put_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            int id = 1;
            var sendModel = new FinancialOperationDTO { OperationId = id, Amount = 400, TransactionsTypeId = 56, OperationDate = DateTime.Today };

            _financialOperationService.Setup(service => service.FinancialOperationExist(id, token))
                                        .ReturnsAsync(true);
            _financialOperationController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _financialOperationController.UpdateFinancialOperation(id, sendModel, token);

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
        public async Task UpdateFinancialOperation_Put_TransactionsTypeNotExist_ReturnsBadRequest()
        {
            //arrange
            int id = 1;
            var sendModel = new FinancialOperationDTO { OperationId = id, Amount = 400, TransactionsTypeId = 56, OperationDate = DateTime.Today };

            _financialOperationService.Setup(service => service.FinancialOperationExist(id, token))
                                        .ReturnsAsync(true);
            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(sendModel.TransactionsTypeId, token))
                                        .ReturnsAsync(false);

            //act
            var result = await _financialOperationController.UpdateFinancialOperation(id, sendModel, token);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeExist(sendModel.TransactionsTypeId, token), Times.Once);
            _financialOperationService.Verify(service => service.FinancialOperationExist(id, token), Times.Once);

            var objectResult = result as ObjectResult;
            Assert.IsNotNull(objectResult);
            Assert.AreEqual(422, objectResult.StatusCode);
            Assert.AreEqual(1, _financialOperationController.ModelState.Count);
            Assert.IsTrue(_financialOperationController.ModelState.ContainsKey(""));
        }

        [TestMethod()]
        public async Task UpdateFinancialOperation_Put_FiledToUpdate_ReturnsServerError()
        {
            //arrange
            int id = 1;
            var sendModel = new FinancialOperationDTO { OperationId = id, Amount = 400, TransactionsTypeId = 56, OperationDate = DateTime.Today };

            _financialOperationService.Setup(service => service.FinancialOperationExist(id, token))
                                        .ReturnsAsync(true);
            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(sendModel.TransactionsTypeId, token))
                                        .ReturnsAsync(true);
            _financialOperationService.Setup(service => service.Update(sendModel, token))
                                        .ReturnsAsync(false);

            //act
            var result = await _financialOperationController.UpdateFinancialOperation(id, sendModel, token);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeExist(sendModel.TransactionsTypeId, token), Times.Once);
            _financialOperationService.Verify(service => service.FinancialOperationExist(id, token), Times.Once);

            var objectResult = result as ObjectResult;
            Assert.IsNotNull(objectResult);
            Assert.AreEqual(500, objectResult.StatusCode);
            Assert.AreEqual(1, _financialOperationController.ModelState.Count);
            Assert.IsTrue(_financialOperationController.ModelState.ContainsKey(""));
            Assert.AreEqual("Something went wrong while updating Financial Operation", _financialOperationController.ModelState.Root.Errors[0].ErrorMessage);
        }

        [TestMethod()]
        public async Task UpdateFinancialOperation_Put_Success_ReturnsOk()
        {
            //arrange
            int id = 1;
            var sendModel = new FinancialOperationDTO { OperationId = id, Amount = 400, TransactionsTypeId = 56, OperationDate = DateTime.Today };

            _financialOperationService.Setup(service => service.FinancialOperationExist(id, token))
                                        .ReturnsAsync(true);
            _transactionsTypeService.Setup(service => service.TransactionsTypeExist(sendModel.TransactionsTypeId, token))
                                        .ReturnsAsync(true);
            _financialOperationService.Setup(service => service.Update(sendModel, token))
                                        .ReturnsAsync(true);

            //act
            var result = await _financialOperationController.UpdateFinancialOperation(id, sendModel, token);

            //assert
            _transactionsTypeService.Verify(service => service.TransactionsTypeExist(sendModel.TransactionsTypeId, token), Times.Once);
            _financialOperationService.Verify(service => service.FinancialOperationExist(id, token), Times.Once);
            _financialOperationService.Verify(service => service.Update(sendModel, token), Times.Once);

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual("Financial Operation updated successfully", okResult.Value);
        }

        [TestMethod()]
        public async Task DeleteFinancialOperation_Delete_FinancialOperationNotExist_ReturnsNotFound()
        {
            //arrange
            int id = 1;

            _financialOperationService.Setup(service => service.FinancialOperationExist(id, token))
                                        .ReturnsAsync(false);

            //act
            var result = await _financialOperationController.DeleteFinancialOperation(id, token);

            //assert
            _financialOperationService.Verify(service => service.FinancialOperationExist(id, token), Times.Once);

            var notFoundResult = result as NotFoundResult;
            Assert.IsNotNull(notFoundResult);
            Assert.AreEqual(404, notFoundResult.StatusCode);
        }

        [TestMethod()]
        public async Task DeleteFinancialOperation_Delete_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            int id = 1;
            
            _financialOperationService.Setup(service => service.FinancialOperationExist(id, token))
                                        .ReturnsAsync(true);
            _financialOperationController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _financialOperationController.DeleteFinancialOperation(id, token);

            //assert
            _financialOperationService.Verify(service => service.FinancialOperationExist(id, token), Times.Once);

            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);

            var serializableError = badRequestResult.Value as SerializableError;
            Assert.IsNotNull(serializableError);
            Assert.IsTrue(serializableError.ContainsKey("Test"));
            Assert.AreEqual(1, serializableError.Count);
        }

        [TestMethod()]
        public async Task DeleteFinancialOperation_Delete_FiledToDelete_ReturnsServerError()
        {
            //arrange
            int id = 1;
     
            _financialOperationService.Setup(service => service.FinancialOperationExist(id, token))
                                        .ReturnsAsync(true);
            _financialOperationService.Setup(service => service.Delete(id, token))
                                        .ReturnsAsync(false);

            //act
            var result = await _financialOperationController.DeleteFinancialOperation(id, token);

            //assert
            _financialOperationService.Verify(service => service.FinancialOperationExist(id, token), Times.Once);
            _financialOperationService.Verify(service => service.Delete(id, token), Times.Once);

            var objectResult = result as ObjectResult;
            Assert.IsNotNull(objectResult);
            Assert.AreEqual(500, objectResult.StatusCode);
            Assert.AreEqual(1, _financialOperationController.ModelState.Count);
            Assert.IsTrue(_financialOperationController.ModelState.ContainsKey(""));
            Assert.AreEqual("Something went wrong while deleting Financial Operation", _financialOperationController.ModelState.Root.Errors[0].ErrorMessage);
        }

        [TestMethod()]
        public async Task DeleteFinancialOperation_Delete_Success_ReturnsOk()
        {
            //arrange
            int id = 1;

            _financialOperationService.Setup(service => service.FinancialOperationExist(id, token))
                                        .ReturnsAsync(true);
            _financialOperationService.Setup(service => service.Delete(id, token))
                                        .ReturnsAsync(true);

            //act
            var result = await _financialOperationController.DeleteFinancialOperation(id, token);

            //assert
            _financialOperationService.Verify(service => service.FinancialOperationExist(id, token), Times.Once);
            _financialOperationService.Verify(service => service.Delete(id, token), Times.Once);

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual("Financial Operation deleted successfully", okResult.Value);
        }
    }
}