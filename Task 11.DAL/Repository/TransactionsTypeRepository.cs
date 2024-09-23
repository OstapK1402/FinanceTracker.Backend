using Microsoft.EntityFrameworkCore;
using Task_11.BLL.Entities;
using Task_11.BLL.Interfaces.IRepository;
using Task_11.DAL.Database;

namespace Task_11.DAL.Repository
{
    public class TransactionsTypeRepository : ITransactionsTypeRepository
    {
        private readonly BankDb _dbContext;
        private readonly DbSet<TransactionsType> dbSet;
        public TransactionsTypeRepository(BankDb dbContext) 
        {
            _dbContext = dbContext;
            dbSet = _dbContext.Set<TransactionsType>();
        }

        public async Task CreateAsync(TransactionsType model, CancellationToken token)
        {
            await dbSet.AddAsync(model, token);
        }

        public Task DeleteAsync(TransactionsType model, CancellationToken token)
        {
            dbSet.Remove(model);
            return Task.CompletedTask;
        }

        public async Task<IEnumerable<TransactionsType>> GetAllAsync(CancellationToken token)
        {
            return await dbSet.AsNoTracking()
                .ToListAsync(token);
        }

        public async Task<TransactionsType?> GetByIdAsync(int id, CancellationToken token)
        {
            return await dbSet.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, token);
        }

        public async Task<TransactionsType?> GetByNameAsync(string name, CancellationToken token)
        {
            return await dbSet.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name == name, token);
        }

        public Task Update(TransactionsType model, CancellationToken token)
        {
            dbSet.Update(model);

            return Task.CompletedTask;
        }
    }
}
