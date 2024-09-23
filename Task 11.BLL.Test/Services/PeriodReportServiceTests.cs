using Moq;
using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Services.Tests
{
    [TestClass()]
    public class PeriodReportServiceTests
    {
        private CancellationToken token;
        private Mock<IFinancialOperationService> _operationService;
        private Mock<ICalculatorService> _calculatorService;
        private IPeriodReportService _periodReportService;

        [TestInitialize]
        public void Setup()
        {
            token = CancellationToken.None;
            _calculatorService = new Mock<ICalculatorService>();
            _operationService = new Mock<IFinancialOperationService>();
            _periodReportService = new PeriodReportService(_operationService.Object, _calculatorService.Object);
        }

        [TestMethod()]
        public async Task GetPeriodReport_WithIncomeAndExpenses_ReturnsCorrectReport()
        {
            //arrange
            var startDate = new DateTime(2024, 01, 01);
            var endDate = DateTime.Today;

            var operations = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test", OperationDate = DateTime.Today },
                new FinancialOperationDTO { OperationId = 3, Amount = 500, TransactionsTypeId = 1, Description = "Test", OperationDate = DateTime.Today }
            };

            var incomeOperations = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO { OperationId = 3, Amount = 500, TransactionsTypeId = 1, Description = "Test", OperationDate = DateTime.Today }
            };

            var expenseOperations = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test", OperationDate = DateTime.Today }
            };

            var expectedIncome = 500m;
            var expectedExpense = 300m;

            _operationService.Setup(service => service.GetAllByPeriod(startDate, endDate, token))
                            .ReturnsAsync(operations);
            _operationService.Setup(service => service.GetAllIsIncomeForPeriod(startDate, endDate, true, token))
                            .ReturnsAsync(incomeOperations);
            _operationService.Setup(service => service.GetAllIsIncomeForPeriod(startDate, endDate, false, token))
                           .ReturnsAsync(expenseOperations);
            _calculatorService.Setup(service => service.CalculateSum(incomeOperations))
                           .Returns(expectedIncome);
            _calculatorService.Setup(service => service.CalculateSum(expenseOperations))
                            .Returns(expectedExpense);

            //act
            var result = await _periodReportService.GetPeriodReport(startDate ,endDate, token);

            //assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedIncome, result.TotalIncome);
            Assert.AreEqual(startDate, result.StartDate);
            Assert.AreEqual(endDate, result.EndDate);
            Assert.AreEqual(-expectedExpense, result.TotalExpenses);
            Assert.AreEqual(operations.Count, result.Operations.Count());
        }

        [TestMethod()]
        public async Task GetPeriodReport_WithNoOperations_ReturnsZeroIncomeAndExpenses()
        {
            //arrange
            var startDate = new DateTime(2024, 01, 01);
            var endDate = DateTime.Today;

            var operations = new List<FinancialOperationDTO>();
            var incomeOperations = new List<FinancialOperationDTO>();
            var expenseOperations = new List<FinancialOperationDTO>();

            var expectedIncome = 0m;
            var expectedExpense = 0m;

            _operationService.Setup(service => service.GetAllByPeriod(startDate, endDate, token))
                            .ReturnsAsync(operations);
            _operationService.Setup(service => service.GetAllIsIncomeForPeriod(startDate, endDate, true, token))
                            .ReturnsAsync(incomeOperations);
            _operationService.Setup(service => service.GetAllIsIncomeForPeriod(startDate, endDate, false, token))
                           .ReturnsAsync(expenseOperations);
            _calculatorService.Setup(service => service.CalculateSum(incomeOperations))
                           .Returns(expectedIncome);
            _calculatorService.Setup(service => service.CalculateSum(expenseOperations))
                            .Returns(expectedExpense);

            //act
            var result = await _periodReportService.GetPeriodReport(startDate, endDate, token);

            //assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedIncome, result.TotalIncome);
            Assert.AreEqual(startDate, result.StartDate);
            Assert.AreEqual(endDate, result.EndDate);
            Assert.AreEqual(-expectedExpense, result.TotalExpenses);
            Assert.AreEqual(operations.Count, result.Operations.Count());
        }

        [TestMethod()]
        public async Task GetPeriodReport_WithOnlyIncome_ReturnsCorrectIncomeAndZeroExpenses()
        {
            //arrange
            var startDate = new DateTime(2024, 01, 01);
            var endDate = DateTime.Today;

            var operations = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test", OperationDate = DateTime.Today },
                new FinancialOperationDTO { OperationId = 4, Amount = 500, TransactionsTypeId = 1, Description = "Test", OperationDate = DateTime.Today }
            };

            var incomeOperations = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO { OperationId = 4, Amount = 500, TransactionsTypeId = 1, Description = "Test", OperationDate = DateTime.Today },
                new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test", OperationDate = DateTime.Today }
            };

            var expenseOperations = new List<FinancialOperationDTO>();

            var expectedIncome = 800m;
            var expectedExpense = 0m;

            _operationService.Setup(service => service.GetAllByPeriod(startDate, endDate, token))
                             .ReturnsAsync(operations);
            _operationService.Setup(service => service.GetAllIsIncomeForPeriod(startDate, endDate, true, token))
                            .ReturnsAsync(incomeOperations);
            _operationService.Setup(service => service.GetAllIsIncomeForPeriod(startDate, endDate, false, token))
                           .ReturnsAsync(expenseOperations);
            _calculatorService.Setup(service => service.CalculateSum(incomeOperations))
                           .Returns(expectedIncome);
            _calculatorService.Setup(service => service.CalculateSum(expenseOperations))
                            .Returns(expectedExpense);

            //act
            var result = await _periodReportService.GetPeriodReport(startDate, endDate, token);

            //assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedIncome, result.TotalIncome);
            Assert.AreEqual(startDate, result.StartDate);
            Assert.AreEqual(endDate, result.EndDate);
            Assert.AreEqual(-expectedExpense, result.TotalExpenses);
            Assert.AreEqual(operations.Count, result.Operations.Count());
        }

        [TestMethod()]
        public async Task GetPeriodReport_WithOnlyExpenses_ReturnsCorrectExpensesAndZeroIncome()
        {
            //arrange
            var startDate = new DateTime(2024, 01, 01);
            var endDate = DateTime.Today;

            var operations = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test", OperationDate = DateTime.Today },
                new FinancialOperationDTO { OperationId = 4, Amount = 500, TransactionsTypeId = 1, Description = "Test", OperationDate = DateTime.Today }
            };

            var incomeOperations = new List<FinancialOperationDTO>();
            var expenseOperations = new List<FinancialOperationDTO>
            {
                new FinancialOperationDTO { OperationId = 4, Amount = 500, TransactionsTypeId = 1, Description = "Test", OperationDate = DateTime.Today },
                new FinancialOperationDTO { OperationId = 1, Amount = 300, TransactionsTypeId = 3, Description = "Test", OperationDate = DateTime.Today }
            };

            var expectedIncome = 0m;
            var expectedExpense = 800m;

            _operationService.Setup(service => service.GetAllByPeriod(startDate, endDate, token))
                            .ReturnsAsync(operations);
            _operationService.Setup(service => service.GetAllIsIncomeForPeriod(startDate, endDate, true, token))
                            .ReturnsAsync(incomeOperations);
            _operationService.Setup(service => service.GetAllIsIncomeForPeriod(startDate, endDate, false, token))
                           .ReturnsAsync(expenseOperations);
            _calculatorService.Setup(service => service.CalculateSum(incomeOperations))
                           .Returns(expectedIncome);
            _calculatorService.Setup(service => service.CalculateSum(expenseOperations))
                            .Returns(expectedExpense);

            //act
            var result = await _periodReportService.GetPeriodReport(startDate, endDate, token);

            //assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedIncome, result.TotalIncome);
            Assert.AreEqual(startDate, result.StartDate);
            Assert.AreEqual(endDate, result.EndDate);
            Assert.AreEqual(-expectedExpense, result.TotalExpenses);
            Assert.AreEqual(operations.Count, result.Operations.Count());
        }
    }
}