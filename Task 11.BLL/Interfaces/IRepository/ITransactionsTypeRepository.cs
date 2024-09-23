using Task_11.BLL.Entities;

namespace Task_11.BLL.Interfaces.IRepository
{
    public interface ITransactionsTypeRepository
    {
        Task<IEnumerable<TransactionsType>> GetAllAsync(CancellationToken token);
        Task<TransactionsType?> GetByIdAsync(int id, CancellationToken token);
        Task<TransactionsType?> GetByNameAsync(string name, CancellationToken token);
        Task CreateAsync(TransactionsType model, CancellationToken token);
        Task Update(TransactionsType model, CancellationToken token);
        Task DeleteAsync(TransactionsType model, CancellationToken token);
    }
}
