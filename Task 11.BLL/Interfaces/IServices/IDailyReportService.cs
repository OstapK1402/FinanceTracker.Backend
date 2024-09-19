using Task_11.BLL.Models.Report;

namespace Task_11.BLL.Interfaces.IServices
{
    public interface IDailyReportService
    {
        Task<DailyReport> GetDailyReport(DateTime date, CancellationToken token);
    }
}
