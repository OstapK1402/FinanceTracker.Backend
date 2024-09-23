using Task_11.BLL.Interfaces.IRepository;
using Task_11.DAL.Database;

namespace Task_11.DAL.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private BankDb _dbContext;
        public IFinancialOperationRepository FinancialOperation { get; private set; }
        public ITransactionsTypeRepository TransactionsType { get; private set; }

        public UnitOfWork(BankDb bankDb, ITransactionsTypeRepository transactionsTypeRepository, IFinancialOperationRepository financialOperationRepository)
        {
            _dbContext = bankDb;
            FinancialOperation = financialOperationRepository;
            TransactionsType = transactionsTypeRepository;
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        public async Task<int> SaveAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
