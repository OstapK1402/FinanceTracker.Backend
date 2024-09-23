using Task_11.BLL.Entities;

namespace Task_11.DAL.Database
{
    public static class Seed
    {
        public static void SeedBankDb(BankDb bankDb)
        {
            if (!bankDb.TransactionsTypes.Any())
            {
                var transactionsTypes = new List<TransactionsType> 
                {
                    new TransactionsType
                    {
                        Name = "Зарплата",
                        IsIncome = true
                    },
                    new TransactionsType
                    {
                        Name = "Оренда",
                        IsIncome = false
                    },
                    new TransactionsType
                    {
                        Name = "Покупки",
                        IsIncome = false,
                    },
                    new TransactionsType
                    {
                        Name = "Інвестиції",
                        IsIncome = true,
                    },
                    new TransactionsType
                    {
                        Name = "Податки",
                        IsIncome = false
                    }
                };

                bankDb.TransactionsTypes.AddRange(transactionsTypes);
                bankDb.SaveChanges();
            }

            if (!bankDb.FinancialOperations.Any())
            {
                var salaryType = bankDb.TransactionsTypes.FirstOrDefault(x => x.Name == "Зарплата");
                var rentType = bankDb.TransactionsTypes.FirstOrDefault(x => x.Name == "Оренда");
                var purchaseType = bankDb.TransactionsTypes.FirstOrDefault(x => x.Name == "Покупки");
                var investmentType = bankDb.TransactionsTypes.FirstOrDefault(x => x.Name == "Інвестиції");
                var taxesType = bankDb.TransactionsTypes.FirstOrDefault(x => x.Name == "Податки");

                var financialOperations = new List<FinancialOperation>
                {
                    new FinancialOperation
                    {
                        Amount = 10000,
                        OperationDate = new DateTime(2024, 1, 14),
                        Description = "Зарплата за січень",
                        TransactionsTypeId = salaryType.Id
                    },
                    new FinancialOperation
                    {
                        Amount = 10500,
                        OperationDate = new DateTime(2024, 2, 14),
                        Description = "Зарплата за лютий",
                        TransactionsTypeId = salaryType.Id
                    },
                    new FinancialOperation
                    {
                        Amount = 5000,
                        OperationDate = new DateTime(2024, 1, 1),
                        Description = "Оренда за січень",
                        TransactionsTypeId = rentType.Id
                    },
                    new FinancialOperation
                    {
                        Amount = 5000,
                        OperationDate = new DateTime(2024, 2, 1),
                        Description = "Оренда за лютий",
                        TransactionsTypeId = purchaseType.Id
                    },
                    new FinancialOperation
                    {
                        Amount = 1200,
                        OperationDate = new DateTime(2024, 1, 20),
                        TransactionsTypeId = purchaseType.Id,
                        Description = "Продуктовий магазин"
                    },
                    new FinancialOperation
                    {
                        Amount = 800,
                        OperationDate = new DateTime(2024, 1, 25),
                        TransactionsTypeId = rentType.Id,
                        Description = "Покупка одягу"
                    },
                    new FinancialOperation
                    {
                        Amount = 15000,
                        OperationDate = new DateTime(2024, 3, 1),
                        TransactionsTypeId = investmentType.Id,
                        Description = "Прибуток з інвестицій"
                    },
                    new FinancialOperation
                    {
                        Amount = 2500,
                        OperationDate = new DateTime(2024, 4, 15),
                        TransactionsTypeId = taxesType.Id,
                        Description = "Податки за перший квартал"
                    }
                };

                bankDb.FinancialOperations.AddRange(financialOperations);
                bankDb.SaveChanges();
            }
        }
    }
}
