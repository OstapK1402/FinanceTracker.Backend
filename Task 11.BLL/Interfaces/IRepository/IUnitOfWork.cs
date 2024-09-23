namespace Task_11.BLL.Interfaces.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        IFinancialOperationRepository FinancialOperation { get; }
        ITransactionsTypeRepository TransactionsType { get; }

        Task<int> SaveAsync();
    }
}
