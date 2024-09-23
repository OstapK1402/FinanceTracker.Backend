using System.ComponentModel.DataAnnotations;

namespace Task_11.BLL.Entities
{
    public class FinancialOperation
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public DateTime OperationDate { get; set; }
        [Required]
        public int TransactionsTypeId { get; set; }
        public TransactionsType TransactionsType { get; set; }
        [MaxLength(300)]
        public string Description { get; set; }

    }
}
