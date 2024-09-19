using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Interfaces.IServices
{
    public interface IFinancialOperationService
    {
        Task<IEnumerable<FinancialOperationDTO>> GetAll(CancellationToken token);
        Task<FinancialOperationDTO> GetById(int id, CancellationToken token);
        Task<IEnumerable<FinancialOperationDTO>> GetAllByDate(DateTime date, CancellationToken token);
        Task<IEnumerable<FinancialOperationDTO>> GetAllByPeriod(DateTime startDate, DateTime endDate, CancellationToken token);
        Task<bool> Create(FinancialOperationDTO modelDTO, CancellationToken token);
        Task<bool> FinancialOperationExist(int id, CancellationToken token);
        Task<bool> Update(FinancialOperationDTO modelDTO, CancellationToken token);
        Task<bool> Delete(int id, CancellationToken token);
        Task<IEnumerable<FinancialOperationDTO>> GetAllIsIncomeForDate(DateTime date, bool isIncome , CancellationToken token);
        Task<IEnumerable<FinancialOperationDTO>> GetAllIsIncomeForPeriod(DateTime startDate, DateTime endDate, bool isIncome, CancellationToken token);
    }
}