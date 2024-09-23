using Microsoft.Extensions.DependencyInjection;
using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Profiles;
using Task_11.BLL.Services;

namespace Task_11.BLL.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBLLService(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(FinancialOperationProfile), typeof(TransactionsTypeProfile));

            services.AddScoped<IFinancialOperationService, FinancialOperationService>();
            services.AddScoped<ITransactionsTypeService, TransactionsTypeService>();
            services.AddScoped<IPeriodReportService, PeriodReportService>();
            services.AddScoped<IDailyReportService, DailyReportService>();
            services.AddScoped<ICalculatorService, CalculatorService>();

            return services;
        }
    }
}