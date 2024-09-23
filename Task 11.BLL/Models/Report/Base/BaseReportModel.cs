using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Models.Report.Base
{
    public abstract class BaseReportModel
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public IEnumerable<FinancialOperationDTO> Operations { get; set; }
    }
}
