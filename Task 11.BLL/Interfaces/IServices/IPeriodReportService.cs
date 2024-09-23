using Task_11.BLL.Models.Report;

namespace Task_11.BLL.Interfaces.IServices
{
    public interface IPeriodReportService
    {
        Task<PeriodReport> GetPeriodReport(DateTime startDate, DateTime endDate, CancellationToken token);
    }
}
