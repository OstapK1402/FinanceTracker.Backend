using Task_11.BLL.Entities;

namespace Task_11.BLL.Interfaces.IRepository
{
    public interface IFinancialOperationRepository
    {
        Task<IEnumerable<FinancialOperation>> GetAllAsync(CancellationToken token);
        Task<IEnumerable<FinancialOperation>> GetAllByDateAsync(DateTime date, CancellationToken token);
        Task<IEnumerable<FinancialOperation>> GetAllByPeriodAsync(DateTime startDate, DateTime endDate, CancellationToken token);
        Task<FinancialOperation?> GetByIdAsync(int id, CancellationToken token);
        Task<bool> CreateAsync(FinancialOperation model, CancellationToken token);
        Task<bool> UpdateAsync(FinancialOperation model, CancellationToken token);
        Task<bool> DeleteAsync(FinancialOperation model, CancellationToken token);
        Task<bool> SaveChangeAsync(CancellationToken token);
    }
}
