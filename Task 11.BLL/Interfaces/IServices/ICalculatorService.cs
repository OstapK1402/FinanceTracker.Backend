using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Interfaces.IServices
{
    public interface ICalculatorService
    {
        decimal CalculateSum(IEnumerable<FinancialOperationDTO> operations);
    }
}
