using System.ComponentModel.DataAnnotations;

namespace Task_11.BLL.Models.DTO
{
    public class TransactionsTypeDTO
    {
        public int TypeId { get; set; }
        [Required(ErrorMessage = "The Name is not filled")]
        public string Name { get; set; }
        public bool IsIncome { get; set; }
    }
}
