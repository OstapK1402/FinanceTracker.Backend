using System.ComponentModel.DataAnnotations;

namespace Task_11.BLL.Entities
{
    public class TransactionsType
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public bool IsIncome { get; set; }

        public ICollection<FinancialOperation> FinancialOperations { get; set; }
    }
}
