using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Interfaces.IServices
{
    public interface ITransactionsTypeService
    {
        Task<IEnumerable<TransactionsTypeDTO>> GetAll(CancellationToken token);
        Task<IEnumerable<TransactionsTypeDTO>> GetAllByIncome(bool isIncome, CancellationToken token);
        Task<TransactionsTypeDTO> GetById(int id, CancellationToken token);
        Task<TransactionsTypeDTO> GetByName(string name, CancellationToken token);
        Task<bool> Create(TransactionsTypeDTO modelDTO, CancellationToken token);
        Task<bool> Update(TransactionsTypeDTO modelDTO, CancellationToken token);
        Task<bool> TransactionsTypeNameCheck (string typeName, CancellationToken token);
        Task<bool> TransactionsTypeExist(int id, CancellationToken token);
        Task<bool> Delete(int id, CancellationToken token);
    }
}