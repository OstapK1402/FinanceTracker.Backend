using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Models.Report;

namespace Task_11.BLL.Services
{
    public class DailyReportService : IDailyReportService
    {
        private readonly IFinancialOperationService _financialOperationService;
        private readonly ICalculatorService _calculatorService;
        public DailyReportService(IFinancialOperationService financialOperationService, ICalculatorService calculatorService) 
        {
            _financialOperationService = financialOperationService;
            _calculatorService = calculatorService;
        }

        public async Task<DailyReport> GetDailyReport(DateTime date, CancellationToken token)
        {
            var report = new DailyReport
            {
                ReportDate = date,
                Operations = await _financialOperationService.GetAllByDate(date, token)
            };

            var operations = await _financialOperationService.GetAllIsIncomeForDate(date, true, token);

            report.TotalIncome = _calculatorService.CalculateSum(operations);

            operations = await _financialOperationService.GetAllIsIncomeForDate(date, false, token);

            report.TotalExpenses = -_calculatorService.CalculateSum(operations);

            return report;
        }
    }
}
