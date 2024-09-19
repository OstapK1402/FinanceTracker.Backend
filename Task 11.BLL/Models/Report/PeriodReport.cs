using Task_11.BLL.Models.Report.Base;

namespace Task_11.BLL.Models.Report
{
    public class PeriodReport : BaseReportModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
