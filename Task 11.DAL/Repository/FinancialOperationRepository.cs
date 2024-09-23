using Microsoft.EntityFrameworkCore;
using Task_11.BLL.Entities;
using Task_11.BLL.Interfaces.IRepository;
using Task_11.DAL.Database;

namespace Task_11.DAL.Repository
{
    public class FinancialOperationRepository : IFinancialOperationRepository
    {
        private readonly BankDb _dbContext;
        private readonly DbSet<FinancialOperation> dbSet;
        public FinancialOperationRepository(BankDb dbContext) 
        {
            _dbContext = dbContext;
            dbSet = _dbContext.Set<FinancialOperation>();
        }

        public async Task CreateAsync(FinancialOperation model, CancellationToken token)
        {
            await dbSet.AddAsync(model, token);
        }

        public Task DeleteAsync(FinancialOperation model, CancellationToken token)
        {
            dbSet.Remove(model);

            return Task.CompletedTask;
        }

        public async Task<IEnumerable<FinancialOperation>> GetAllAsync(CancellationToken token)
        {
           return await dbSet.AsNoTracking()
                .Include(x => x.TransactionsType)
                .ToListAsync(token);
        }

        public async Task<IEnumerable<FinancialOperation>> GetAllByDateAsync(DateTime date, CancellationToken token)
        {
            return await dbSet.AsNoTracking()
                .Include(x => x.TransactionsType)
                .Where(x => x.OperationDate.Date == date)
                .ToListAsync(token);
        }

        public async Task<IEnumerable<FinancialOperation>> GetAllByPeriodAsync(DateTime startDate, DateTime endDate, CancellationToken token)
        {
            return await dbSet.AsNoTracking()
                .Include(x => x.TransactionsType)
                .Where(x => x.OperationDate.Date >= startDate && x.OperationDate.Date <= endDate)
                .ToListAsync(token);
        }

        public async Task<FinancialOperation?> GetByIdAsync(int id, CancellationToken token)
        {
            return await dbSet.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, token);
        }

        public Task UpdateAsync(FinancialOperation model, CancellationToken token)
        {
            dbSet.Update(model);

            return Task.CompletedTask;
        }
    }
}
