using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Services
{
    public class CalculatorService : ICalculatorService
    {
        public decimal CalculateSum(IEnumerable<FinancialOperationDTO> operations)
        {
            decimal sum = 0;

            foreach (FinancialOperationDTO operation in operations)
            {
                sum += operation.Amount;
            }

            return sum;
        }
    }
}
