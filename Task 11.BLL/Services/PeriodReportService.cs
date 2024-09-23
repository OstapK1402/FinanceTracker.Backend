using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Models.Report;

namespace Task_11.BLL.Services
{
    public class PeriodReportService : IPeriodReportService
    {
        private readonly IFinancialOperationService _financialOperationService;
        private readonly ICalculatorService _calculatorService;

        public PeriodReportService(IFinancialOperationService financialOperationService, ICalculatorService calculatorService) 
        {
            _financialOperationService = financialOperationService;
            _calculatorService = calculatorService;
        }

        public async Task<PeriodReport> GetPeriodReport(DateTime startDate, DateTime endDate, CancellationToken token)
        {
            var report = new PeriodReport 
            {
                StartDate = startDate,
                EndDate = endDate,
                Operations = await _financialOperationService.GetAllByPeriod(startDate, endDate, token)
            };

            var operations = await _financialOperationService.GetAllIsIncomeForPeriod(startDate, endDate, true, token);

            report.TotalIncome = _calculatorService.CalculateSum(operations);

            operations = await _financialOperationService.GetAllIsIncomeForPeriod(startDate, endDate, false, token);

            report.TotalExpenses = -_calculatorService.CalculateSum(operations);

            return report;
        }
    }
}
