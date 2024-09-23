using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Services.Tests
{
    [TestClass()]
    public class CalculatorServiceTests
    {
        private readonly ICalculatorService _calculatorService = new CalculatorService();

        [TestMethod()]
        public void CalculateSum_WithMultipleOperations_ReturnsSum()
        {
            //arrange
            var financialOperations = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, OperationDate = DateTime.Today},
                new FinancialOperationDTO { OperationId = 2, Amount = 1000, TransactionsTypeId = 2, OperationDate = DateTime.Today},
                new FinancialOperationDTO { OperationId = 3, Amount = 500, TransactionsTypeId = 1, OperationDate = DateTime.Today },
            };

            decimal expected = 1800;

            //act
            var result = _calculatorService.CalculateSum(financialOperations);

            //assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expected, result);
        }

        [TestMethod()]
        public void CalculateSum_WithEmptyList_ReturnsZero()
        {
            //arrange
            var financialOperations = new List<FinancialOperationDTO>();

            //act
            var result = _calculatorService.CalculateSum(financialOperations);

            //assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result);
        }
    }
}