using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Task_11.BLL.Interfaces.IRepository;
using Task_11.DAL.Database;
using Task_11.DAL.Repository;

namespace Task_11.DAL.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDALService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<BankDb>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
            );

            services.AddScoped<IFinancialOperationRepository, FinancialOperationRepository>();
            services.AddScoped<ITransactionsTypeRepository, TransactionsTypeRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
